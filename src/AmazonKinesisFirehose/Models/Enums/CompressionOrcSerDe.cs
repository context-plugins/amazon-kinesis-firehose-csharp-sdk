using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The compression code to use over data blocks. The default is SNAPPY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompressionOrcSerDe>))]
public sealed class CompressionOrcSerDe : OpenStringEnum<CompressionOrcSerDe>
{
    private CompressionOrcSerDe(string value) : base(value)
    {
    }

    public static readonly CompressionOrcSerDe None = new("NONE");

    public static readonly CompressionOrcSerDe Zlib = new("ZLIB");

    public static readonly CompressionOrcSerDe Snappy = new("SNAPPY");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onZlib,
        Func<TResult> onSnappy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Zlib => onZlib(),
            _ when this == Snappy => onSnappy(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onZlib, Action onSnappy, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Zlib) onZlib();
        else if (this == Snappy) onSnappy();
        else otherwise(Value);
    }
}
