using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDeliveryStreams>))]
public sealed class XAmzTargetListDeliveryStreams : OpenStringEnum<XAmzTargetListDeliveryStreams>
{
    private XAmzTargetListDeliveryStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDeliveryStreams Firehose20150804ListDeliveryStreams = new(
        "Firehose_20150804.ListDeliveryStreams");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804ListDeliveryStreams,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804ListDeliveryStreams => onFirehose20150804ListDeliveryStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804ListDeliveryStreams, Action<string> otherwise)
    {
        if (this == Firehose20150804ListDeliveryStreams) onFirehose20150804ListDeliveryStreams();
        else otherwise(Value);
    }
}
