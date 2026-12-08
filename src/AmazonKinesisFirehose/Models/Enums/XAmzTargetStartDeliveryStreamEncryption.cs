using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartDeliveryStreamEncryption>))]
public sealed class XAmzTargetStartDeliveryStreamEncryption : OpenStringEnum<XAmzTargetStartDeliveryStreamEncryption>
{
    private XAmzTargetStartDeliveryStreamEncryption(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartDeliveryStreamEncryption Firehose20150804StartDeliveryStreamEncryption = new(
        "Firehose_20150804.StartDeliveryStreamEncryption");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804StartDeliveryStreamEncryption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Firehose20150804StartDeliveryStreamEncryption => onFirehose20150804StartDeliveryStreamEncryption(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804StartDeliveryStreamEncryption, Action<string> otherwise)
    {
        if (this == Firehose20150804StartDeliveryStreamEncryption) onFirehose20150804StartDeliveryStreamEncryption();
        else otherwise(Value);
    }
}
