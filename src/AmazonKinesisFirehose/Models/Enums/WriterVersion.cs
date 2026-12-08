using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Indicates the version of row format to output. The possible values are V1 and V2. The default is V1.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriterVersion>))]
public sealed class WriterVersion : OpenStringEnum<WriterVersion>
{
    private WriterVersion(string value) : base(value)
    {
    }

    public static readonly WriterVersion V1 = new("V1");

    public static readonly WriterVersion V2 = new("V2");

    public TResult Match<TResult>(Func<TResult> onV1, Func<TResult> onV2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V1 => onV1(),
            _ when this == V2 => onV2(),
            _ => otherwise(Value)
        };

    public void Match(Action onV1, Action onV2, Action<string> otherwise)
    {
        if (this == V1) onV1();
        else if (this == V2) onV2();
        else otherwise(Value);
    }
}
