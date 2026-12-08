using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Defines how documents should be delivered to Amazon S3. When it is set to FailedDocumentsOnly, Firehose writes any documents that could not be indexed to the configured Amazon S3 destination, with AmazonOpenSearchService-failed/ appended to the key prefix. When set to AllDocuments, Firehose delivers all incoming records to Amazon S3, and also writes failed documents with AmazonOpenSearchService-failed/ appended to the prefix. For more information, see Amazon S3 Backup for the Amazon OpenSearch Service Destination. Default value is FailedDocumentsOnly. You can't change this backup mode after yo
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeElasticsearchDestinationConfiguration>))]
public sealed class S3BackupModeElasticsearchDestinationConfiguration : OpenStringEnum<S3BackupModeElasticsearchDestinationConfiguration>
{
    private S3BackupModeElasticsearchDestinationConfiguration(string value) : base(value)
    {
    }

    public static readonly S3BackupModeElasticsearchDestinationConfiguration FailedDocumentsOnly = new(
        "FailedDocumentsOnly");

    public static readonly S3BackupModeElasticsearchDestinationConfiguration AllDocuments = new("AllDocuments");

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
