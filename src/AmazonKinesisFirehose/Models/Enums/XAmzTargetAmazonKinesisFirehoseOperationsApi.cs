using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonKinesisFirehoseOperationsApi>))]
public sealed class XAmzTargetAmazonKinesisFirehoseOperationsApi : OpenStringEnum<XAmzTargetAmazonKinesisFirehoseOperationsApi>
{
    private XAmzTargetAmazonKinesisFirehoseOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonKinesisFirehoseOperationsApi Firehose20150804ListTagsForDeliveryStream = new(
        "Firehose_20150804.ListTagsForDeliveryStream");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804ListTagsForDeliveryStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804ListTagsForDeliveryStream => onFirehose20150804ListTagsForDeliveryStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804ListTagsForDeliveryStream, Action<string> otherwise)
    {
        if (this == Firehose20150804ListTagsForDeliveryStream) onFirehose20150804ListTagsForDeliveryStream();
        else otherwise(Value);
    }
}
