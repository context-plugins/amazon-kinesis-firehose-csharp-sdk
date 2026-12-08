using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record DirectPutSourceConfiguration
{
    /// <summary>
    /// The value that you configure for this parameter is for information purpose only and does not affect Firehose delivery throughput limit. You can use the Firehose Limits form to request a throughput limit increase.
    /// </summary>
    [JsonPropertyName("ThroughputHintInMBs")]
    public required int ThroughputHintInMBs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
