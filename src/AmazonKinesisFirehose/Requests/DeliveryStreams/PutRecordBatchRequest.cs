using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.DeliveryStreams;

/// <summary>
/// The inputs of the PutRecordBatch operation.
/// </summary>
public sealed record PutRecordBatchRequest
{
    public required XAmzTargetPutRecordBatch XAmzTarget { get; init; }
}
