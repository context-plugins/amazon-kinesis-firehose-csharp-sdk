using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record DescribeDeliveryStreamOutput
{
    [JsonPropertyName("DeliveryStreamDescription")]
    public required DeliveryStreamDescription DeliveryStreamDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
