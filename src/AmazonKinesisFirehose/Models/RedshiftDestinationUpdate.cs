using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record RedshiftDestinationUpdate
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services credentials. For more information, see Amazon Resource Names (ARNs) and Amazon Web Services Service Namespaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleARN")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The database connection string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterJDBCURL")]
    public string? ClusterJdbcurl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyCommand")]
    public CopyCommand? CopyCommand { get; init; }

    /// <summary>
    /// The name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The user password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryOptions")]
    public RedshiftRetryOptions? RetryOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Update")]
    public S3DestinationUpdate? S3Update { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingConfiguration")]
    public ProcessingConfiguration? ProcessingConfiguration { get; init; }

    /// <summary>
    /// You can update a Firehose stream to enable Amazon S3 backup if it is disabled. If backup is enabled, you can't update the Firehose stream to disable it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BackupMode")]
    public S3BackupModeWithoutAllDocuments? S3BackupMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BackupUpdate")]
    public S3DestinationUpdate? S3BackupUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptions")]
    public CloudWatchLoggingOptions? CloudWatchLoggingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerConfiguration")]
    public SecretsManagerConfiguration? SecretsManagerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
