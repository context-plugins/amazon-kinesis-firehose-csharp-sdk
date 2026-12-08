using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Amazon OpenSearch Service index rotation period. Index rotation appends a timestamp to IndexName to facilitate the expiration of old data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexRotationPeriodAmazonopensearchserviceDestinationUpdate>))]
public sealed class IndexRotationPeriodAmazonopensearchserviceDestinationUpdate : OpenStringEnum<IndexRotationPeriodAmazonopensearchserviceDestinationUpdate>
{
    private IndexRotationPeriodAmazonopensearchserviceDestinationUpdate(string value) : base(value)
    {
    }

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationUpdate NoRotation = new("NoRotation");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationUpdate OneHour = new("OneHour");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationUpdate OneDay = new("OneDay");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationUpdate OneWeek = new("OneWeek");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationUpdate OneMonth = new("OneMonth");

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
