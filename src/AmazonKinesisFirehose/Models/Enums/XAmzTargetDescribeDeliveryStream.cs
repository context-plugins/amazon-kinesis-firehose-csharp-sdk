using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDeliveryStream>))]
public sealed class XAmzTargetDescribeDeliveryStream : OpenStringEnum<XAmzTargetDescribeDeliveryStream>
{
    private XAmzTargetDescribeDeliveryStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDeliveryStream Firehose20150804DescribeDeliveryStream = new(
        "Firehose_20150804.DescribeDeliveryStream");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804DescribeDeliveryStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804DescribeDeliveryStream => onFirehose20150804DescribeDeliveryStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804DescribeDeliveryStream, Action<string> otherwise)
    {
        if (this == Firehose20150804DescribeDeliveryStream) onFirehose20150804DescribeDeliveryStream();
        else otherwise(Value);
    }
}
