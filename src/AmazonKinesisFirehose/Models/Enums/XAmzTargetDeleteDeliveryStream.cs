using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDeliveryStream>))]
public sealed class XAmzTargetDeleteDeliveryStream : OpenStringEnum<XAmzTargetDeleteDeliveryStream>
{
    private XAmzTargetDeleteDeliveryStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDeliveryStream Firehose20150804DeleteDeliveryStream = new(
        "Firehose_20150804.DeleteDeliveryStream");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804DeleteDeliveryStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804DeleteDeliveryStream => onFirehose20150804DeleteDeliveryStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804DeleteDeliveryStream, Action<string> otherwise)
    {
        if (this == Firehose20150804DeleteDeliveryStream) onFirehose20150804DeleteDeliveryStream();
        else otherwise(Value);
    }
}
