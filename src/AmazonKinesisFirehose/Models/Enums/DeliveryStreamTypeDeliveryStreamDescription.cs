using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Firehose stream type. This can be one of the following values: DirectPut: Provider applications access the Firehose stream directly. KinesisStreamAsSource: The Firehose stream uses a Kinesis data stream as a source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryStreamTypeDeliveryStreamDescription>))]
public sealed class DeliveryStreamTypeDeliveryStreamDescription : OpenStringEnum<DeliveryStreamTypeDeliveryStreamDescription>
{
    private DeliveryStreamTypeDeliveryStreamDescription(string value) : base(value)
    {
    }

    public static readonly DeliveryStreamTypeDeliveryStreamDescription DirectPut = new("DirectPut");

    public static readonly DeliveryStreamTypeDeliveryStreamDescription KinesisStreamAsSource = new(
        "KinesisStreamAsSource");

    public static readonly DeliveryStreamTypeDeliveryStreamDescription MskAsSource = new("MSKAsSource");

    public static readonly DeliveryStreamTypeDeliveryStreamDescription DatabaseAsSource = new("DatabaseAsSource");

    public TResult Match<TResult>(Func<TResult> onDirectPut,
        Func<TResult> onKinesisStreamAsSource,
        Func<TResult> onMskAsSource,
        Func<TResult> onDatabaseAsSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectPut => onDirectPut(),
            _ when this == KinesisStreamAsSource => onKinesisStreamAsSource(),
            _ when this == MskAsSource => onMskAsSource(),
            _ when this == DatabaseAsSource => onDatabaseAsSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectPut,
        Action onKinesisStreamAsSource,
        Action onMskAsSource,
        Action onDatabaseAsSource,
        Action<string> otherwise)
    {
        if (this == DirectPut) onDirectPut();
        else if (this == KinesisStreamAsSource) onKinesisStreamAsSource();
        else if (this == MskAsSource) onMskAsSource();
        else if (this == DatabaseAsSource) onDatabaseAsSource();
        else otherwise(Value);
    }
}
