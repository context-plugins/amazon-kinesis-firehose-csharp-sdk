using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The version of the file to write. The possible values are V0_11 and V0_12. The default is V0_12.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatVersion>))]
public sealed class FormatVersion : OpenStringEnum<FormatVersion>
{
    private FormatVersion(string value) : base(value)
    {
    }

    public static readonly FormatVersion V011 = new("V0_11");

    public static readonly FormatVersion V012 = new("V0_12");

    public TResult Match<TResult>(Func<TResult> onV011, Func<TResult> onV012, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V011 => onV011(),
            _ when this == V012 => onV012(),
            _ => otherwise(Value)
        };

    public void Match(Action onV011, Action onV012, Action<string> otherwise)
    {
        if (this == V011) onV011();
        else if (this == V012) onV012();
        else otherwise(Value);
    }
}
