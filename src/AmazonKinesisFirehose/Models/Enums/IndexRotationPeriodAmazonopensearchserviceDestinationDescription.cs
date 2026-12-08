using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The Amazon OpenSearch Service index rotation period
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndexRotationPeriodAmazonopensearchserviceDestinationDescription>))]
public sealed class IndexRotationPeriodAmazonopensearchserviceDestinationDescription : OpenStringEnum<IndexRotationPeriodAmazonopensearchserviceDestinationDescription>
{
    private IndexRotationPeriodAmazonopensearchserviceDestinationDescription(string value) : base(value)
    {
    }

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationDescription NoRotation = new(
        "NoRotation");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationDescription OneHour = new("OneHour");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationDescription OneDay = new("OneDay");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationDescription OneWeek = new("OneWeek");

    public static readonly IndexRotationPeriodAmazonopensearchserviceDestinationDescription OneMonth = new("OneMonth");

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
