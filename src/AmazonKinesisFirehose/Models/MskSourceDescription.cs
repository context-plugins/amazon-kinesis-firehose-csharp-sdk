using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record MskSourceDescription
{
    /// <summary>
    /// The ARN of the Amazon MSK cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MSKClusterARN")]
    public string? MskClusterArn { get; init; }

    /// <summary>
    /// The topic name within the Amazon MSK cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicName")]
    public string? TopicName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationConfiguration")]
    public AuthenticationConfiguration? AuthenticationConfiguration { get; init; }

    /// <summary>
    /// Firehose starts retrieving records from the topic within the Amazon MSK cluster starting with this timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryStartTimestamp")]
    public DateTimeOffset? DeliveryStartTimestamp { get; init; }

    /// <summary>
    /// The start date and time in UTC for the offset position within your MSK topic from where Firehose begins to read. By default, this is set to timestamp when Firehose becomes Active. If you want to create a Firehose stream with Earliest start position from SDK or CLI, you need to set the ReadFromTimestampUTC parameter to Epoch (1970-01-01T00:00:00Z).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadFromTimestamp")]
    public DateTimeOffset? ReadFromTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
