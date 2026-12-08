using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record DatabaseSourceConfiguration
{
    /// <summary>
    /// The type of database engine. This can be one of the following values. MySQL PostgreSQL Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeMySql Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The endpoint of the database server. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("Endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port of the database. This can be one of the following values. 3306 for MySQL database type 5432 for PostgreSQL database type Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    /// <summary>
    /// The mode to enable or disable SSL when Firehose connects to the database endpoint. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSLMode")]
    public SslMode? SslMode { get; init; }

    [JsonPropertyName("Databases")]
    public required DatabaseList Databases
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Tables")]
    public required DatabaseTableList Tables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    [JsonPropertyName("SnapshotWatermarkTable")]
    public required string SnapshotWatermarkTable
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DatabaseSourceAuthenticationConfiguration")]
    public required DatabaseSourceAuthenticationConfiguration DatabaseSourceAuthenticationConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DatabaseSourceVPCConfiguration")]
    public required DatabaseSourceVpcConfiguration DatabaseSourceVpcConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatabaseSourceConfiguration? other)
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
        hash.AddValue(DatabaseSourceAuthenticationConfiguration);
        hash.AddValue(DatabaseSourceVpcConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
