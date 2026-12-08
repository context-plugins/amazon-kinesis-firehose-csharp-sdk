using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Firehose uses the content encoding to compress the body of a request before sending the request to the destination. For more information, see Content-Encoding in MDN Web Docs, the official Mozilla documentation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContentEncoding>))]
public sealed class ContentEncoding : OpenStringEnum<ContentEncoding>
{
    private ContentEncoding(string value) : base(value)
    {
    }

    public static readonly ContentEncoding None = new("NONE");

    public static readonly ContentEncoding Gzip = new("GZIP");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onGzip, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Gzip => onGzip(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onGzip, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Gzip) onGzip();
        else otherwise(Value);
    }
}
