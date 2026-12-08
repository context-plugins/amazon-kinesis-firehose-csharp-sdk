using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record HttpEndpointRetryOptions
{
    /// <summary>
    /// The total amount of time that Firehose spends on retries. This duration starts after the initial attempt to send data to the custom destination via HTTPS endpoint fails. It doesn't include the periods during which Firehose waits for acknowledgment from the specified destination after each attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DurationInSeconds")]
    public int? DurationInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
