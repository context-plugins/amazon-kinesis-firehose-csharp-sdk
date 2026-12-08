using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Specifies how you want Firehose to back up documents to Amazon S3. When set to FailedDocumentsOnly, Firehose writes any data that could not be indexed to the configured Amazon S3 destination. When set to AllEvents, Firehose delivers all incoming records to Amazon S3, and also writes failed documents to Amazon S3. The default value is FailedEventsOnly. You can update this backup mode from FailedEventsOnly to AllEvents. You can't update it from AllEvents to FailedEventsOnly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeSplunkDestinationUpdate>))]
public sealed class S3BackupModeSplunkDestinationUpdate : OpenStringEnum<S3BackupModeSplunkDestinationUpdate>
{
    private S3BackupModeSplunkDestinationUpdate(string value) : base(value)
    {
    }

    public static readonly S3BackupModeSplunkDestinationUpdate FailedEventsOnly = new("FailedEventsOnly");

    public static readonly S3BackupModeSplunkDestinationUpdate AllEvents = new("AllEvents");

    public TResult Match<TResult>(Func<TResult> onFailedEventsOnly,
        Func<TResult> onAllEvents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailedEventsOnly => onFailedEventsOnly(),
            _ when this == AllEvents => onAllEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailedEventsOnly, Action onAllEvents, Action<string> otherwise)
    {
        if (this == FailedEventsOnly) onFailedEventsOnly();
        else if (this == AllEvents) onAllEvents();
        else otherwise(Value);
    }
}
