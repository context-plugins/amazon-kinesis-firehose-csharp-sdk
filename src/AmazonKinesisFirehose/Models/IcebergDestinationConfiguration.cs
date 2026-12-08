using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record IcebergDestinationConfiguration
{
    /// <summary>
    /// Provides a list of DestinationTableConfigurations which Firehose uses to deliver data to Apache Iceberg Tables. Firehose will write data with insert if table specific configuration is not provided here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTableConfigurationList")]
    public IReadOnlyList<DestinationTableConfiguration>? DestinationTableConfigurationList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchemaEvolutionConfiguration")]
    public SchemaEvolutionConfiguration? SchemaEvolutionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableCreationConfiguration")]
    public TableCreationConfiguration? TableCreationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferingHints")]
    public BufferingHints? BufferingHints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptions")]
    public CloudWatchLoggingOptions? CloudWatchLoggingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingConfiguration")]
    public ProcessingConfiguration? ProcessingConfiguration { get; init; }

    /// <summary>
    /// Describes how Firehose will backup records. Currently,S3 backup only supports FailedDataOnly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BackupMode")]
    public S3BackupModeIcebergDestinationConfiguration? S3BackupMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryOptions")]
    public RetryOptionsModel? RetryOptions { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role to be assumed by Firehose for calling Apache Iceberg Tables.
    /// </summary>
    [JsonPropertyName("RoleARN")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes whether all incoming data for this delivery stream will be append only (inserts only and not for updates and deletes) for Iceberg delivery. This feature is only applicable for Apache Iceberg Tables. The default value is false. If you set this value to true, Firehose automatically increases the throughput limit of a stream based on the throttling levels of the stream. If you set this parameter to true for a stream with updates and deletes, you will see out of order delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppendOnly")]
    public bool? AppendOnly { get; init; }

    [JsonPropertyName("CatalogConfiguration")]
    public required CatalogConfiguration CatalogConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("S3Configuration")]
    public required S3DestinationConfiguration S3Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IcebergDestinationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationTableConfigurationList.ValueEquals(other.DestinationTableConfigurationList)
            && SchemaEvolutionConfiguration.ValueEquals(other.SchemaEvolutionConfiguration)
            && TableCreationConfiguration.ValueEquals(other.TableCreationConfiguration)
            && BufferingHints.ValueEquals(other.BufferingHints)
            && CloudWatchLoggingOptions.ValueEquals(other.CloudWatchLoggingOptions)
            && ProcessingConfiguration.ValueEquals(other.ProcessingConfiguration)
            && S3BackupMode.ValueEquals(other.S3BackupMode)
            && RetryOptions.ValueEquals(other.RetryOptions)
            && RoleArn.ValueEquals(other.RoleArn)
            && AppendOnly.ValueEquals(other.AppendOnly)
            && CatalogConfiguration.ValueEquals(other.CatalogConfiguration)
            && S3Configuration.ValueEquals(other.S3Configuration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationTableConfigurationList);
        hash.AddValue(SchemaEvolutionConfiguration);
        hash.AddValue(TableCreationConfiguration);
        hash.AddValue(BufferingHints);
        hash.AddValue(CloudWatchLoggingOptions);
        hash.AddValue(ProcessingConfiguration);
        hash.AddValue(S3BackupMode);
        hash.AddValue(RetryOptions);
        hash.AddValue(RoleArn);
        hash.AddValue(AppendOnly);
        hash.AddValue(CatalogConfiguration);
        hash.AddValue(S3Configuration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
