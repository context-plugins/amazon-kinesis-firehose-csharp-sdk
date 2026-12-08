using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Defines how documents should be delivered to Amazon S3. When it is set to FailedDocumentsOnly, Firehose writes any documents that could not be indexed to the configured Amazon S3 destination, with AmazonOpenSearchService-failed/ appended to the key prefix. When set to AllDocuments, Firehose delivers all incoming records to Amazon S3, and also writes failed documents with AmazonOpenSearchService-failed/ appended to the prefix.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupMode>))]
public sealed class S3BackupMode : OpenStringEnum<S3BackupMode>
{
    private S3BackupMode(string value) : base(value)
    {
    }

    public static readonly S3BackupMode FailedDocumentsOnly = new("FailedDocumentsOnly");

    public static readonly S3BackupMode AllDocuments = new("AllDocuments");

    public TResult Match<TResult>(Func<TResult> onFailedDocumentsOnly,
        Func<TResult> onAllDocuments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailedDocumentsOnly => onFailedDocumentsOnly(),
            _ when this == AllDocuments => onAllDocuments(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailedDocumentsOnly, Action onAllDocuments, Action<string> otherwise)
    {
        if (this == FailedDocumentsOnly) onFailedDocumentsOnly();
        else if (this == AllDocuments) onAllDocuments();
        else otherwise(Value);
    }
}
