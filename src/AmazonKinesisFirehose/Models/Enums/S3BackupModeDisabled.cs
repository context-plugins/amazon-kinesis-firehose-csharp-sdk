using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Amazon S3 backup mode. After you create a Firehose stream, you can update it to enable Amazon S3 backup if it is disabled. If backup is enabled, you can't update the Firehose stream to disable it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeDisabled>))]
public sealed class S3BackupModeDisabled : OpenStringEnum<S3BackupModeDisabled>
{
    private S3BackupModeDisabled(string value) : base(value)
    {
    }

    public static readonly S3BackupModeDisabled Disabled = new("Disabled");

    public static readonly S3BackupModeDisabled Enabled = new("Enabled");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
