using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The principal that sent the request to take the current snapshot on the table. Amazon Data Firehose is in preview release and is subject to change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequestedBy>))]
public sealed class RequestedBy : OpenStringEnum<RequestedBy>
{
    private RequestedBy(string value) : base(value)
    {
    }

    public static readonly RequestedBy User = new("USER");

    public static readonly RequestedBy Firehose = new("FIREHOSE");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onFirehose, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Firehose => onFirehose(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onFirehose, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Firehose) onFirehose();
        else otherwise(Value);
    }
}
