using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Defines how documents should be delivered to Amazon S3. When set to FailedDocumentsOnly, Firehose writes any data that could not be indexed to the configured Amazon S3 destination. When set to AllDocuments, Firehose delivers all incoming records to Amazon S3, and also writes failed documents to Amazon S3. Default value is FailedDocumentsOnly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeSplunkDestinationDescription>))]
public sealed class S3BackupModeSplunkDestinationDescription : OpenStringEnum<S3BackupModeSplunkDestinationDescription>
{
    private S3BackupModeSplunkDestinationDescription(string value) : base(value)
    {
    }

    public static readonly S3BackupModeSplunkDestinationDescription FailedEventsOnly = new("FailedEventsOnly");

    public static readonly S3BackupModeSplunkDestinationDescription AllEvents = new("AllEvents");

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
