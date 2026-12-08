using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the ListDeliveryStreams operation.
/// </summary>
public sealed record ListDeliveryStreamsRequest
{
    public required XAmzTargetListDeliveryStreams XAmzTarget { get; init; }
}
