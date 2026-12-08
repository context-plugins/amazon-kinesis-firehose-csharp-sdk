using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The status of the Firehose stream. If the status of a Firehose stream is CREATING_FAILED, this status doesn't change, and you can't invoke CreateDeliveryStream again on it. However, you can invoke the DeleteDeliveryStream operation to delete it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryStreamStatus>))]
public sealed class DeliveryStreamStatus : OpenStringEnum<DeliveryStreamStatus>
{
    private DeliveryStreamStatus(string value) : base(value)
    {
    }

    public static readonly DeliveryStreamStatus Creating = new("CREATING");

    public static readonly DeliveryStreamStatus CreatingFailed = new("CREATING_FAILED");

    public static readonly DeliveryStreamStatus Deleting = new("DELETING");

    public static readonly DeliveryStreamStatus DeletingFailed = new("DELETING_FAILED");

    public static readonly DeliveryStreamStatus Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreatingFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeletingFailed,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreatingFailed => onCreatingFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeletingFailed => onDeletingFailed(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreatingFailed,
        Action onDeleting,
        Action onDeletingFailed,
        Action onActive,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreatingFailed) onCreatingFailed();
        else if (this == Deleting) onDeleting();
        else if (this == DeletingFailed) onDeletingFailed();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
