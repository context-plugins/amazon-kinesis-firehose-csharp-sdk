using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.Operations;

/// <summary>
/// The inputs of the ListTagsForDeliveryStream operation.
/// </summary>
public sealed record ListTagsForDeliveryStreamRequest
{
    public required XAmzTargetAmazonKinesisFirehoseOperationsApi XAmzTarget { get; init; }
}
