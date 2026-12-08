using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the UpdateDestination operation.
/// </summary>
public sealed record UpdateDestinationRequest
{
    public required XAmzTargetUpdateDestination XAmzTarget { get; init; }
}
