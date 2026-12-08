using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Amazon S3 backup mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3BackupModeVariantBcjtcs>))]
public sealed class S3BackupModeVariantBcjtcs : OpenStringEnum<S3BackupModeVariantBcjtcs>
{
    private S3BackupModeVariantBcjtcs(string value) : base(value)
    {
    }

    public static readonly S3BackupModeVariantBcjtcs FailedDocumentsOnly = new("FailedDocumentsOnly");

    public static readonly S3BackupModeVariantBcjtcs AllDocuments = new("AllDocuments");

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
