using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagDeliveryStream>))]
public sealed class XAmzTargetUntagDeliveryStream : OpenStringEnum<XAmzTargetUntagDeliveryStream>
{
    private XAmzTargetUntagDeliveryStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagDeliveryStream Firehose20150804UntagDeliveryStream = new(
        "Firehose_20150804.UntagDeliveryStream");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804UntagDeliveryStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804UntagDeliveryStream => onFirehose20150804UntagDeliveryStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804UntagDeliveryStream, Action<string> otherwise)
    {
        if (this == Firehose20150804UntagDeliveryStream) onFirehose20150804UntagDeliveryStream();
        else otherwise(Value);
    }
}
