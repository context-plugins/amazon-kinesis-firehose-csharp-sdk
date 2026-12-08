using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagDeliveryStream>))]
public sealed class XAmzTargetTagDeliveryStream : OpenStringEnum<XAmzTargetTagDeliveryStream>
{
    private XAmzTargetTagDeliveryStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagDeliveryStream Firehose20150804TagDeliveryStream = new(
        "Firehose_20150804.TagDeliveryStream");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804TagDeliveryStream, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804TagDeliveryStream => onFirehose20150804TagDeliveryStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804TagDeliveryStream, Action<string> otherwise)
    {
        if (this == Firehose20150804TagDeliveryStream) onFirehose20150804TagDeliveryStream();
        else otherwise(Value);
    }
}
