using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.Operations;

/// <summary>
/// The inputs of the StopDeliveryStreamEncryption operation.
/// </summary>
public sealed record StopDeliveryStreamEncryptionRequest
{
    public required XAmzTargetStopDeliveryStreamEncryption XAmzTarget { get; init; }
}
