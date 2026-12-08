using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopDeliveryStreamEncryption>))]
public sealed class XAmzTargetStopDeliveryStreamEncryption : OpenStringEnum<XAmzTargetStopDeliveryStreamEncryption>
{
    private XAmzTargetStopDeliveryStreamEncryption(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopDeliveryStreamEncryption Firehose20150804StopDeliveryStreamEncryption = new(
        "Firehose_20150804.StopDeliveryStreamEncryption");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804StopDeliveryStreamEncryption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Firehose20150804StopDeliveryStreamEncryption => onFirehose20150804StopDeliveryStreamEncryption(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804StopDeliveryStreamEncryption, Action<string> otherwise)
    {
        if (this == Firehose20150804StopDeliveryStreamEncryption) onFirehose20150804StopDeliveryStreamEncryption();
        else otherwise(Value);
    }
}
