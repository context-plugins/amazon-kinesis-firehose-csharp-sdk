using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record StartDeliveryStreamEncryptionInput
{
    /// <summary>
    /// The name of the Firehose stream for which you want to enable server-side encryption (SSE).
    /// </summary>
    [JsonPropertyName("DeliveryStreamName")]
    public required string DeliveryStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryStreamEncryptionConfigurationInput")]
    public DeliveryStreamEncryptionConfigurationInput? DeliveryStreamEncryptionConfigurationInput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
