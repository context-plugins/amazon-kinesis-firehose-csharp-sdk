using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record DestinationTableConfiguration
{
    /// <summary>
    /// Specifies the name of the Apache Iceberg Table.
    /// </summary>
    [JsonPropertyName("DestinationTableName")]
    public required string DestinationTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Apache Iceberg database.
    /// </summary>
    [JsonPropertyName("DestinationDatabaseName")]
    public required string DestinationDatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of unique keys for a given Apache Iceberg table. Firehose will use these for running Create, Update, or Delete operations on the given Iceberg table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueKeys")]
    public IReadOnlyList<string>? UniqueKeys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionSpec")]
    public PartitionSpec? PartitionSpec { get; init; }

    /// <summary>
    /// The table specific S3 error output prefix. All the errors that occurred while delivering to this table will be prefixed with this value in S3 destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ErrorOutputPrefix")]
    public string? S3ErrorOutputPrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DestinationTableConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationTableName.ValueEquals(other.DestinationTableName)
            && DestinationDatabaseName.ValueEquals(other.DestinationDatabaseName)
            && UniqueKeys.ValueEquals(other.UniqueKeys)
            && PartitionSpec.ValueEquals(other.PartitionSpec)
            && S3ErrorOutputPrefix.ValueEquals(other.S3ErrorOutputPrefix)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationTableName);
        hash.AddValue(DestinationDatabaseName);
        hash.AddValue(UniqueKeys);
        hash.AddValue(PartitionSpec);
        hash.AddValue(S3ErrorOutputPrefix);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
