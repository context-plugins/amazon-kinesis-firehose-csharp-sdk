using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The compression code to use over data blocks. The possible values are UNCOMPRESSED, SNAPPY, and GZIP, with the default being SNAPPY. Use SNAPPY for higher decompression speed. Use GZIP if the compression ratio is more important than speed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Compression>))]
public sealed class Compression : OpenStringEnum<Compression>
{
    private Compression(string value) : base(value)
    {
    }

    public static readonly Compression Uncompressed = new("UNCOMPRESSED");

    public static readonly Compression Gzip = new("GZIP");

    public static readonly Compression Snappy = new("SNAPPY");

    public TResult Match<TResult>(Func<TResult> onUncompressed,
        Func<TResult> onGzip,
        Func<TResult> onSnappy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Uncompressed => onUncompressed(),
            _ when this == Gzip => onGzip(),
            _ when this == Snappy => onSnappy(),
            _ => otherwise(Value)
        };

    public void Match(Action onUncompressed, Action onGzip, Action onSnappy, Action<string> otherwise)
    {
        if (this == Uncompressed) onUncompressed();
        else if (this == Gzip) onGzip();
        else if (this == Snappy) onSnappy();
        else otherwise(Value);
    }
}
