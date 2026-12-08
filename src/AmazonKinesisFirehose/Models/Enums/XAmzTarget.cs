using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget Firehose20150804CreateDeliveryStream = new(
        "Firehose_20150804.CreateDeliveryStream");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804CreateDeliveryStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804CreateDeliveryStream => onFirehose20150804CreateDeliveryStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804CreateDeliveryStream, Action<string> otherwise)
    {
        if (this == Firehose20150804CreateDeliveryStream) onFirehose20150804CreateDeliveryStream();
        else otherwise(Value);
    }
}
