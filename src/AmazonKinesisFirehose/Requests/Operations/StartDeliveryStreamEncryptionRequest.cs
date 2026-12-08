using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Requests.Operations;

/// <summary>
/// The inputs of the StartDeliveryStreamEncryption operation.
/// </summary>
public sealed record StartDeliveryStreamEncryptionRequest
{
    public required XAmzTargetStartDeliveryStreamEncryption XAmzTarget { get; init; }
}
