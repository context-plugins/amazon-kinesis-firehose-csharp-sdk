using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record PartitionField
{
    /// <summary>
    /// The column name to be configured in partition spec. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("SourceName")]
    public required string SourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
