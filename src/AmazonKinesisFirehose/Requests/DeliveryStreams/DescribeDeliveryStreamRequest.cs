using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the DescribeDeliveryStream operation.
/// </summary>
public sealed record DescribeDeliveryStreamRequest
{
    public required XAmzTargetDescribeDeliveryStream XAmzTarget { get; init; }
}
