using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Choose an S3 backup mode. Once you set the mode as AllData, you can not change it to FailedDataOnly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeSnowflakeDestinationUpdate>))]
public sealed class S3BackupModeSnowflakeDestinationUpdate : OpenStringEnum<S3BackupModeSnowflakeDestinationUpdate>
{
    private S3BackupModeSnowflakeDestinationUpdate(string value) : base(value)
    {
    }

    public static readonly S3BackupModeSnowflakeDestinationUpdate FailedDataOnly = new("FailedDataOnly");

    public static readonly S3BackupModeSnowflakeDestinationUpdate AllData = new("AllData");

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
