using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record AmazonOpenSearchServerlessDestinationUpdate
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role to be assumed by Firehose for calling the Serverless offering for Amazon OpenSearch Service Configuration API and for indexing documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleARN")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The endpoint to use when communicating with the collection in the Serverless offering for Amazon OpenSearch Service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectionEndpoint")]
    public string? CollectionEndpoint { get; init; }

    /// <summary>
    /// The Serverless offering for Amazon OpenSearch Service index name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexName")]
    public string? IndexName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferingHints")]
    public AmazonOpenSearchServerlessBufferingHints? BufferingHints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryOptions")]
    public AmazonOpenSearchServerlessRetryOptions? RetryOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Update")]
    public S3DestinationUpdate? S3Update { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingConfiguration")]
    public ProcessingConfiguration? ProcessingConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptions")]
    public CloudWatchLoggingOptions? CloudWatchLoggingOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
