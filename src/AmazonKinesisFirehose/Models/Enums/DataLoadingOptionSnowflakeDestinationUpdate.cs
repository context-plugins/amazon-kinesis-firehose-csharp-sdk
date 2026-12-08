using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// JSON keys mapped to table column names or choose to split the JSON payload where content is mapped to a record content column and source metadata is mapped to a record metadata column.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataLoadingOptionSnowflakeDestinationUpdate>))]
public sealed class DataLoadingOptionSnowflakeDestinationUpdate : OpenStringEnum<DataLoadingOptionSnowflakeDestinationUpdate>
{
    private DataLoadingOptionSnowflakeDestinationUpdate(string value) : base(value)
    {
    }

    public static readonly DataLoadingOptionSnowflakeDestinationUpdate JsonMapping = new("JSON_MAPPING");

    public static readonly DataLoadingOptionSnowflakeDestinationUpdate VariantContentMapping = new(
        "VARIANT_CONTENT_MAPPING");

    public static readonly DataLoadingOptionSnowflakeDestinationUpdate VariantContentAndMetadataMapping = new(
        "VARIANT_CONTENT_AND_METADATA_MAPPING");

    public TResult Match<TResult>(Func<TResult> onJsonMapping,
        Func<TResult> onVariantContentMapping,
        Func<TResult> onVariantContentAndMetadataMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == JsonMapping => onJsonMapping(),
            _ when this == VariantContentMapping => onVariantContentMapping(),
            _ when this == VariantContentAndMetadataMapping => onVariantContentAndMetadataMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onJsonMapping,
        Action onVariantContentMapping,
        Action onVariantContentAndMetadataMapping,
        Action<string> otherwise)
    {
        if (this == JsonMapping) onJsonMapping();
        else if (this == VariantContentMapping) onVariantContentMapping();
        else if (this == VariantContentAndMetadataMapping) onVariantContentAndMetadataMapping();
        else otherwise(Value);
    }
}
