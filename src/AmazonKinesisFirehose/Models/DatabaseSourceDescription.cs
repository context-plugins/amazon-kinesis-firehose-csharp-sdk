using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record DatabaseSourceDescription
{
    /// <summary>
    /// The type of database engine. This can be one of the following values. MySQL PostgreSQL Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeMySql? Type { get; init; }

    /// <summary>
    /// The endpoint of the database server. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    /// The port of the database. This can be one of the following values. 3306 for MySQL database type 5432 for PostgreSQL database type Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The mode to enable or disable SSL when Firehose connects to the database endpoint. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSLMode")]
    public SslMode? SslMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Databases")]
    public DatabaseList? Databases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tables")]
    public DatabaseTableList? Tables { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Columns")]
    public DatabaseColumnList? Columns { get; init; }

    /// <summary>
    /// The optional list of table and column names used as unique key columns when taking snapshot if the tables don’t have primary keys configured. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SurrogateKeys")]
    public IReadOnlyList<string>? SurrogateKeys { get; init; }

    /// <summary>
    /// The fully qualified name of the table in source database endpoint that Firehose uses to track snapshot progress. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotWatermarkTable")]
    public string? SnapshotWatermarkTable { get; init; }

    /// <summary>
    /// The structure that describes the snapshot information of a table in source database endpoint that Firehose reads. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotInfo")]
    public IReadOnlyList<DatabaseSnapshotInfo>? SnapshotInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseSourceAuthenticationConfiguration")]
    public DatabaseSourceAuthenticationConfiguration? DatabaseSourceAuthenticationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseSourceVPCConfiguration")]
    public DatabaseSourceVpcConfiguration? DatabaseSourceVpcConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatabaseSourceDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Endpoint.ValueEquals(other.Endpoint)
            && Port.ValueEquals(other.Port)
            && SslMode.ValueEquals(other.SslMode)
            && Databases.ValueEquals(other.Databases)
            && Tables.ValueEquals(other.Tables)
            && Columns.ValueEquals(other.Columns)
            && SurrogateKeys.ValueEquals(other.SurrogateKeys)
            && SnapshotWatermarkTable.ValueEquals(other.SnapshotWatermarkTable)
            && SnapshotInfo.ValueEquals(other.SnapshotInfo)
            && DatabaseSourceAuthenticationConfiguration.ValueEquals(other.DatabaseSourceAuthenticationConfiguration)
            && DatabaseSourceVpcConfiguration.ValueEquals(other.DatabaseSourceVpcConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Endpoint);
        hash.AddValue(Port);
        hash.AddValue(SslMode);
        hash.AddValue(Databases);
        hash.AddValue(Tables);
        hash.AddValue(Columns);
        hash.AddValue(SurrogateKeys);
        hash.AddValue(SnapshotWatermarkTable);
        hash.AddValue(SnapshotInfo);
        hash.AddValue(DatabaseSourceAuthenticationConfiguration);
        hash.AddValue(DatabaseSourceVpcConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
