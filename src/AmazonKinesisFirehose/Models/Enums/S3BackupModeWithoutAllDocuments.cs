using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// You can update a Firehose stream to enable Amazon S3 backup if it is disabled. If backup is enabled, you can't update the Firehose stream to disable it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeWithoutAllDocuments>))]
public sealed class S3BackupModeWithoutAllDocuments : OpenStringEnum<S3BackupModeWithoutAllDocuments>
{
    private S3BackupModeWithoutAllDocuments(string value) : base(value)
    {
    }

    public static readonly S3BackupModeWithoutAllDocuments Disabled = new("Disabled");

    public static readonly S3BackupModeWithoutAllDocuments Enabled = new("Enabled");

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
