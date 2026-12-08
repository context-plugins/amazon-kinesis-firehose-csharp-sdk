using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Specifically override existing encryption information to ensure that no encryption is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NoEncryptionConfig>))]
public sealed class NoEncryptionConfig : OpenStringEnum<NoEncryptionConfig>
{
    private NoEncryptionConfig(string value) : base(value)
    {
    }

    public static readonly NoEncryptionConfig NoEncryption = new("NoEncryption");

    public TResult Match<TResult>(Func<TResult> onNoEncryption, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoEncryption => onNoEncryption(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoEncryption, Action<string> otherwise)
    {
        if (this == NoEncryption) onNoEncryption();
        else otherwise(Value);
    }
}
