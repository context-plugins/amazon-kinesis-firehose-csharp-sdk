using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record AmazonopensearchserviceDestinationConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role to be assumed by Firehose for calling the Amazon OpenSearch Service Configuration API and for indexing documents.
    /// </summary>
    [JsonPropertyName("RoleARN")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the Amazon OpenSearch Service domain. The IAM role must have permissions for DescribeElasticsearchDomain, DescribeElasticsearchDomains, and DescribeElasticsearchDomainConfig after assuming the role specified in RoleARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainARN")]
    public string? DomainArn { get; init; }

    /// <summary>
    /// The endpoint to use when communicating with the cluster. Specify either this ClusterEndpoint or the DomainARN field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterEndpoint")]
    public string? ClusterEndpoint { get; init; }

    /// <summary>
    /// The ElasticsearAmazon OpenSearch Service index name.
    /// </summary>
    [JsonPropertyName("IndexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon OpenSearch Service type name. For Elasticsearch 6.x, there can be only one type per index. If you try to specify a new type for an existing index that already has another type, Firehose returns an error during run time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeName")]
    public string? TypeName { get; init; }

    /// <summary>
    /// The Amazon OpenSearch Service index rotation period. Index rotation appends a timestamp to the IndexName to facilitate the expiration of old data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexRotationPeriod")]
    public IndexRotationPeriod? IndexRotationPeriod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferingHints")]
    public AmazonopensearchserviceBufferingHints? BufferingHints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryOptions")]
    public AmazonopensearchserviceRetryOptions? RetryOptions { get; init; }

    /// <summary>
    /// Defines how documents should be delivered to Amazon S3. When it is set to FailedDocumentsOnly, Firehose writes any documents that could not be indexed to the configured Amazon S3 destination, with AmazonOpenSearchService-failed/ appended to the key prefix. When set to AllDocuments, Firehose delivers all incoming records to Amazon S3, and also writes failed documents with AmazonOpenSearchService-failed/ appended to the prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BackupMode")]
    public S3BackupMode? S3BackupMode { get; init; }

    [JsonPropertyName("S3Configuration")]
    public required S3DestinationConfiguration S3Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingConfiguration")]
    public ProcessingConfiguration? ProcessingConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptions")]
    public CloudWatchLoggingOptions? CloudWatchLoggingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public VpcConfiguration? VpcConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentIdOptions")]
    public DocumentIdOptions? DocumentIdOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
