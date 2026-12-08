using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Describes how Firehose will backup records. Currently,Firehose only supports FailedDataOnly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeWithoutFailedDocumentsOnly>))]
public sealed class S3BackupModeWithoutFailedDocumentsOnly : OpenStringEnum<S3BackupModeWithoutFailedDocumentsOnly>
{
    private S3BackupModeWithoutFailedDocumentsOnly(string value) : base(value)
    {
    }

    public static readonly S3BackupModeWithoutFailedDocumentsOnly FailedDataOnly = new("FailedDataOnly");

    public static readonly S3BackupModeWithoutFailedDocumentsOnly AllData = new("AllData");

    public TResult Match<TResult>(Func<TResult> onFailedDataOnly,
        Func<TResult> onAllData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailedDataOnly => onFailedDataOnly(),
            _ when this == AllData => onAllData(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailedDataOnly, Action onAllData, Action<string> otherwise)
    {
        if (this == FailedDataOnly) onFailedDataOnly();
        else if (this == AllData) onAllData();
        else otherwise(Value);
    }
}
