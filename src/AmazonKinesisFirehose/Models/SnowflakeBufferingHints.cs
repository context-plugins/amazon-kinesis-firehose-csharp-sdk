using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record SnowflakeBufferingHints
{
    /// <summary>
    /// Buffer incoming data to the specified size, in MBs, before delivering it to the destination. The default value is 128.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SizeInMBs")]
    public int? SizeInMBs { get; init; }

    /// <summary>
    /// Buffer incoming data for the specified period of time, in seconds, before delivering it to the destination. The default value is 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntervalInSeconds")]
    public int? IntervalInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
