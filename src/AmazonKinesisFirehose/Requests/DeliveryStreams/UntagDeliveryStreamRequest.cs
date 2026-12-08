using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the UntagDeliveryStream operation.
/// </summary>
public sealed record UntagDeliveryStreamRequest
{
    public required XAmzTargetUntagDeliveryStream XAmzTarget { get; init; }
}
