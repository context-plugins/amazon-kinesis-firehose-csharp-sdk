using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// This type can be either "Raw" or "Event."
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HecEndpointType>))]
public sealed class HecEndpointType : OpenStringEnum<HecEndpointType>
{
    private HecEndpointType(string value) : base(value)
    {
    }

    public static readonly HecEndpointType Raw = new("Raw");

    public static readonly HecEndpointType Event = new("Event");

    public TResult Match<TResult>(Func<TResult> onRaw, Func<TResult> onEvent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Raw => onRaw(),
            _ when this == Event => onEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onRaw, Action onEvent, Action<string> otherwise)
    {
        if (this == Raw) onRaw();
        else if (this == Event) onEvent();
        else otherwise(Value);
    }
}
