using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// When the FIREHOSE_DEFAULT option is chosen, Firehose generates a unique document ID for each record based on a unique internal identifier. The generated document ID is stable across multiple delivery attempts, which helps prevent the same record from being indexed multiple times with different document IDs. When the NO_DOCUMENT_ID option is chosen, Firehose does not include any document IDs in the requests it sends to the Amazon OpenSearch Service. This causes the Amazon OpenSearch Service domain to generate document IDs. In case of multiple delivery attempts, this may cause the same record to
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultDocumentIdFormat>))]
public sealed class DefaultDocumentIdFormat : OpenStringEnum<DefaultDocumentIdFormat>
{
    private DefaultDocumentIdFormat(string value) : base(value)
    {
    }

    public static readonly DefaultDocumentIdFormat FirehoseDefault = new("FIREHOSE_DEFAULT");

    public static readonly DefaultDocumentIdFormat NoDocumentId = new("NO_DOCUMENT_ID");

    public TResult Match<TResult>(Func<TResult> onFirehoseDefault,
        Func<TResult> onNoDocumentId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FirehoseDefault => onFirehoseDefault(),
            _ when this == NoDocumentId => onNoDocumentId(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehoseDefault, Action onNoDocumentId, Action<string> otherwise)
    {
        if (this == FirehoseDefault) onFirehoseDefault();
        else if (this == NoDocumentId) onNoDocumentId();
        else otherwise(Value);
    }
}
