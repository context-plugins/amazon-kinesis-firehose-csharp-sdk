using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the PutRecord operation.
/// </summary>
public sealed record PutRecordRequest
{
    public required XAmzTargetPutRecord XAmzTarget { get; init; }
}
