using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the DeleteDeliveryStream operation.
/// </summary>
public sealed record DeleteDeliveryStreamRequest
{
    public required XAmzTargetDeleteDeliveryStream XAmzTarget { get; init; }
}
