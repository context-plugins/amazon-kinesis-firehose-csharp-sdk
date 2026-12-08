using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The compression format. If no value is specified, the default is UNCOMPRESSED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompressionFormatVariantZivqhv>))]
public sealed class CompressionFormatVariantZivqhv : OpenStringEnum<CompressionFormatVariantZivqhv>
{
    private CompressionFormatVariantZivqhv(string value) : base(value)
    {
    }

    public static readonly CompressionFormatVariantZivqhv Uncompressed = new("UNCOMPRESSED");

    public static readonly CompressionFormatVariantZivqhv Gzip = new("GZIP");

    public static readonly CompressionFormatVariantZivqhv Zip = new("ZIP");

    public static readonly CompressionFormatVariantZivqhv Snappy = new("Snappy");

    public static readonly CompressionFormatVariantZivqhv HadoopSnappy = new("HADOOP_SNAPPY");

    public TResult Match<TResult>(Func<TResult> onUncompressed,
        Func<TResult> onGzip,
        Func<TResult> onZip,
        Func<TResult> onSnappy,
        Func<TResult> onHadoopSnappy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Uncompressed => onUncompressed(),
            _ when this == Gzip => onGzip(),
            _ when this == Zip => onZip(),
            _ when this == Snappy => onSnappy(),
            _ when this == HadoopSnappy => onHadoopSnappy(),
            _ => otherwise(Value)
        };

    public void Match(Action onUncompressed,
        Action onGzip,
        Action onZip,
        Action onSnappy,
        Action onHadoopSnappy,
        Action<string> otherwise)
    {
        if (this == Uncompressed) onUncompressed();
        else if (this == Gzip) onGzip();
        else if (this == Zip) onZip();
        else if (this == Snappy) onSnappy();
        else if (this == HadoopSnappy) onHadoopSnappy();
        else otherwise(Value);
    }
}
