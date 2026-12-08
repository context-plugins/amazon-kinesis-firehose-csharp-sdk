using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the CreateDeliveryStream operation.
/// </summary>
public sealed record CreateDeliveryStreamRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
