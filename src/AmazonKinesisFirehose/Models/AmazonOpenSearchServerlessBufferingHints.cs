using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record AmazonOpenSearchServerlessBufferingHints
{
    /// <summary>
    /// Buffer incoming data for the specified period of time, in seconds, before delivering it to the destination. The default value is 300 (5 minutes).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntervalInSeconds")]
    public int? IntervalInSeconds { get; init; }

    /// <summary>
    /// Buffer incoming data to the specified size, in MBs, before delivering it to the destination. The default value is 5. We recommend setting this parameter to a value greater than the amount of data you typically ingest into the Firehose stream in 10 seconds. For example, if you typically ingest data at 1 MB/sec, the value should be 10 MB or higher.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SizeInMBs")]
    public int? SizeInMBs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
