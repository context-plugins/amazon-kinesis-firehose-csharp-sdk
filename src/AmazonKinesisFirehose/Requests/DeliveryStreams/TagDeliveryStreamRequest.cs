using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the TagDeliveryStream operation.
/// </summary>
public sealed record TagDeliveryStreamRequest
{
    public required XAmzTargetTagDeliveryStream XAmzTarget { get; init; }
}
