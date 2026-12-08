using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Amazon S3 backup mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeEnabled>))]
public sealed class S3BackupModeEnabled : OpenStringEnum<S3BackupModeEnabled>
{
    private S3BackupModeEnabled(string value) : base(value)
    {
    }

    public static readonly S3BackupModeEnabled Disabled = new("Disabled");

    public static readonly S3BackupModeEnabled Enabled = new("Enabled");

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
