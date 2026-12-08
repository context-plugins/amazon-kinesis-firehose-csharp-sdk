using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record StopDeliveryStreamEncryptionInput
{
    /// <summary>
    /// The name of the Firehose stream for which you want to disable server-side encryption (SSE).
    /// </summary>
    [JsonPropertyName("DeliveryStreamName")]
    public required string DeliveryStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
