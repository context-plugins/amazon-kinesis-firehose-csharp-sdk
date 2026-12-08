using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Choose an S3 backup mode
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeFailedDataOnly>))]
public sealed class S3BackupModeFailedDataOnly : OpenStringEnum<S3BackupModeFailedDataOnly>
{
    private S3BackupModeFailedDataOnly(string value) : base(value)
    {
    }

    public static readonly S3BackupModeFailedDataOnly FailedDataOnly = new("FailedDataOnly");

    public static readonly S3BackupModeFailedDataOnly AllData = new("AllData");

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
