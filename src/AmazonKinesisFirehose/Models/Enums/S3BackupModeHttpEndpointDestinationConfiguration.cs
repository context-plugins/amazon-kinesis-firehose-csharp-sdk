using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Describes the S3 bucket backup options for the data that Firehose delivers to the HTTP endpoint destination. You can back up all documents (AllData) or only the documents that Firehose could not deliver to the specified HTTP endpoint destination (FailedDataOnly).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeHttpEndpointDestinationConfiguration>))]
public sealed class S3BackupModeHttpEndpointDestinationConfiguration : OpenStringEnum<S3BackupModeHttpEndpointDestinationConfiguration>
{
    private S3BackupModeHttpEndpointDestinationConfiguration(string value) : base(value)
    {
    }

    public static readonly S3BackupModeHttpEndpointDestinationConfiguration FailedDataOnly = new("FailedDataOnly");

    public static readonly S3BackupModeHttpEndpointDestinationConfiguration AllData = new("AllData");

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
