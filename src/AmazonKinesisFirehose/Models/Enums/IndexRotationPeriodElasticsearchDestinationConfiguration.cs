using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Elasticsearch index rotation period. Index rotation appends a timestamp to the IndexName to facilitate the expiration of old data. For more information, see Index Rotation for the Amazon OpenSearch Service Destination. The default value is OneDay.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexRotationPeriodElasticsearchDestinationConfiguration>))]
public sealed class IndexRotationPeriodElasticsearchDestinationConfiguration : OpenStringEnum<IndexRotationPeriodElasticsearchDestinationConfiguration>
{
    private IndexRotationPeriodElasticsearchDestinationConfiguration(string value) : base(value)
    {
    }

    public static readonly IndexRotationPeriodElasticsearchDestinationConfiguration NoRotation = new("NoRotation");

    public static readonly IndexRotationPeriodElasticsearchDestinationConfiguration OneHour = new("OneHour");

    public static readonly IndexRotationPeriodElasticsearchDestinationConfiguration OneDay = new("OneDay");

    public static readonly IndexRotationPeriodElasticsearchDestinationConfiguration OneWeek = new("OneWeek");

    public static readonly IndexRotationPeriodElasticsearchDestinationConfiguration OneMonth = new("OneMonth");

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
