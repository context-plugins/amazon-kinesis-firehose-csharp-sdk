using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDestination>))]
public sealed class XAmzTargetUpdateDestination : OpenStringEnum<XAmzTargetUpdateDestination>
{
    private XAmzTargetUpdateDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDestination Firehose20150804UpdateDestination = new(
        "Firehose_20150804.UpdateDestination");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804UpdateDestination, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804UpdateDestination => onFirehose20150804UpdateDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804UpdateDestination, Action<string> otherwise)
    {
        if (this == Firehose20150804UpdateDestination) onFirehose20150804UpdateDestination();
        else otherwise(Value);
    }
}
