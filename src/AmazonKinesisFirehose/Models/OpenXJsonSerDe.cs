using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record OpenXJsonSerDe
{
    /// <summary>
    /// When set to true, specifies that the names of the keys include dots and that you want Firehose to replace them with underscores. This is useful because Apache Hive does not allow dots in column names. For example, if the JSON contains a key whose name is "a.b", you can define the column name to be "a_b" when using this option. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConvertDotsInJsonKeysToUnderscores")]
    public bool? ConvertDotsInJsonKeysToUnderscores { get; init; }

    /// <summary>
    /// When set to true, which is the default, Firehose converts JSON keys to lowercase before deserializing them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaseInsensitive")]
    public bool? CaseInsensitive { get; init; }

    /// <summary>
    /// Maps column names to JSON keys that aren't identical to the column names. This is useful when the JSON contains keys that are Hive keywords. For example, timestamp is a Hive keyword. If you have a JSON key named timestamp, set this parameter to {"ts": "timestamp"} to map this key to a column named ts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColumnToJsonKeyMappings")]
    public IReadOnlyDictionary<string, string>? ColumnToJsonKeyMappings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpenXJsonSerDe? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConvertDotsInJsonKeysToUnderscores.ValueEquals(other.ConvertDotsInJsonKeysToUnderscores)
            && CaseInsensitive.ValueEquals(other.CaseInsensitive)
            && ColumnToJsonKeyMappings.ValueEquals(other.ColumnToJsonKeyMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConvertDotsInJsonKeysToUnderscores);
        hash.AddValue(CaseInsensitive);
        hash.AddValue(ColumnToJsonKeyMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
