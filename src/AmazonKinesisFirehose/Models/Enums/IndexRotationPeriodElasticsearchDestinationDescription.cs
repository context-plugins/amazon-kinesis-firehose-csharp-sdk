using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Elasticsearch index rotation period
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexRotationPeriodElasticsearchDestinationDescription>))]
public sealed class IndexRotationPeriodElasticsearchDestinationDescription : OpenStringEnum<IndexRotationPeriodElasticsearchDestinationDescription>
{
    private IndexRotationPeriodElasticsearchDestinationDescription(string value) : base(value)
    {
    }

    public static readonly IndexRotationPeriodElasticsearchDestinationDescription NoRotation = new("NoRotation");

    public static readonly IndexRotationPeriodElasticsearchDestinationDescription OneHour = new("OneHour");

    public static readonly IndexRotationPeriodElasticsearchDestinationDescription OneDay = new("OneDay");

    public static readonly IndexRotationPeriodElasticsearchDestinationDescription OneWeek = new("OneWeek");

    public static readonly IndexRotationPeriodElasticsearchDestinationDescription OneMonth = new("OneMonth");

    public TResult Match<TResult>(Func<TResult> onNoRotation,
        Func<TResult> onOneHour,
        Func<TResult> onOneDay,
        Func<TResult> onOneWeek,
        Func<TResult> onOneMonth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoRotation => onNoRotation(),
            _ when this == OneHour => onOneHour(),
            _ when this == OneDay => onOneDay(),
            _ when this == OneWeek => onOneWeek(),
            _ when this == OneMonth => onOneMonth(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoRotation,
        Action onOneHour,
        Action onOneDay,
        Action onOneWeek,
        Action onOneMonth,
        Action<string> otherwise)
    {
        if (this == NoRotation) onNoRotation();
        else if (this == OneHour) onOneHour();
        else if (this == OneDay) onOneDay();
        else if (this == OneWeek) onOneWeek();
        else if (this == OneMonth) onOneMonth();
        else otherwise(Value);
    }
}
