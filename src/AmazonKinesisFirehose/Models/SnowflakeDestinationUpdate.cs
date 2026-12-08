using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record SnowflakeDestinationUpdate
{
    /// <summary>
    /// URL for accessing your Snowflake account. This URL must include your account identifier. Note that the protocol (https://) and port number are optional.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountUrl")]
    public string? AccountUrl { get; init; }

    /// <summary>
    /// The private key used to encrypt your Snowflake client. For information, see Using Key Pair Authentication &amp; Key Rotation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateKey")]
    public string? PrivateKey { get; init; }

    /// <summary>
    /// Passphrase to decrypt the private key when the key is encrypted. For information, see Using Key Pair Authentication &amp; Key Rotation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyPassphrase")]
    public string? KeyPassphrase { get; init; }

    /// <summary>
    /// User login name for the Snowflake account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("User")]
    public string? User { get; init; }

    /// <summary>
    /// All data in Snowflake is maintained in databases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Database")]
    public string? Database { get; init; }

    /// <summary>
    /// Each database consists of one or more schemas, which are logical groupings of database objects, such as tables and views
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schema")]
    public string? Schema { get; init; }

    /// <summary>
    /// All data in Snowflake is stored in database tables, logically structured as collections of columns and rows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Table")]
    public string? Table { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnowflakeRoleConfiguration")]
    public SnowflakeRoleConfiguration? SnowflakeRoleConfiguration { get; init; }

    /// <summary>
    /// JSON keys mapped to table column names or choose to split the JSON payload where content is mapped to a record content column and source metadata is mapped to a record metadata column.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataLoadingOption")]
    public DataLoadingOptionSnowflakeDestinationUpdate? DataLoadingOption { get; init; }

    /// <summary>
    /// The name of the record metadata column
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetaDataColumnName")]
    public string? MetaDataColumnName { get; init; }

    /// <summary>
    /// The name of the content metadata column
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentColumnName")]
    public string? ContentColumnName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptions")]
    public CloudWatchLoggingOptions? CloudWatchLoggingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingConfiguration")]
    public ProcessingConfiguration? ProcessingConfiguration { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Snowflake role
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleARN")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryOptions")]
    public SnowflakeRetryOptions? RetryOptions { get; init; }

    /// <summary>
    /// Choose an S3 backup mode. Once you set the mode as AllData, you can not change it to FailedDataOnly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BackupMode")]
    public S3BackupModeSnowflakeDestinationUpdate? S3BackupMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Update")]
    public S3DestinationUpdate? S3Update { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerConfiguration")]
    public SecretsManagerConfiguration? SecretsManagerConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferingHints")]
    public SnowflakeBufferingHints? BufferingHints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
