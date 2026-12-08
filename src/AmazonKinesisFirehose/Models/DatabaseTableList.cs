using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record DatabaseTableList
{
    /// <summary>
    /// The list of table patterns in source database endpoint to be included for Firehose to read from. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Include")]
    public IReadOnlyList<string>? Include { get; init; }

    /// <summary>
    /// The list of table patterns in source database endpoint to be excluded for Firehose to read from. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclude")]
    public IReadOnlyList<string>? Exclude { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatabaseTableList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Include.ValueEquals(other.Include)
            && Exclude.ValueEquals(other.Exclude)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Include);
        hash.AddValue(Exclude);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
