using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The type of connectivity used to access the Amazon MSK cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Connectivity>))]
public sealed class Connectivity : OpenStringEnum<Connectivity>
{
    private Connectivity(string value) : base(value)
    {
    }

    public static readonly Connectivity Public = new("PUBLIC");

    public static readonly Connectivity Private = new("PRIVATE");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onPrivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onPrivate, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else otherwise(Value);
    }
}
