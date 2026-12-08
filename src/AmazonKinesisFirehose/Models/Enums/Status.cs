using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The status of the current snapshot of the table. Amazon Data Firehose is in preview release and is subject to change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status InProgress = new("IN_PROGRESS");

    public static readonly Status Complete = new("COMPLETE");

    public static readonly Status Suspended = new("SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onComplete, Action onSuspended, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
