using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record ExtendedS3DestinationConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services credentials. For more information, see Amazon Resource Names (ARNs) and Amazon Web Services Service Namespaces.
    /// </summary>
    [JsonPropertyName("RoleARN")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the S3 bucket. For more information, see Amazon Resource Names (ARNs) and Amazon Web Services Service Namespaces.
    /// </summary>
    [JsonPropertyName("BucketARN")]
    public required string BucketArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The "YYYY/MM/DD/HH" time format prefix is automatically used for delivered Amazon S3 files. You can also specify a custom prefix, as described in Custom Prefixes for Amazon S3 Objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Prefix")]
    public string? Prefix { get; init; }

    /// <summary>
    /// A prefix that Firehose evaluates and adds to failed records before writing them to S3. This prefix appears immediately following the bucket name. For information about how to specify this prefix, see Custom Prefixes for Amazon S3 Objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorOutputPrefix")]
    public string? ErrorOutputPrefix { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferingHints")]
    public BufferingHints? BufferingHints { get; init; }

    /// <summary>
    /// The compression format. If no value is specified, the default is UNCOMPRESSED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompressionFormat")]
    public CompressionFormatVariantZivqhv? CompressionFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionConfiguration")]
    public EncryptionConfiguration? EncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptions")]
    public CloudWatchLoggingOptions? CloudWatchLoggingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingConfiguration")]
    public ProcessingConfiguration? ProcessingConfiguration { get; init; }

    /// <summary>
    /// The Amazon S3 backup mode. After you create a Firehose stream, you can update it to enable Amazon S3 backup if it is disabled. If backup is enabled, you can't update the Firehose stream to disable it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BackupMode")]
    public S3BackupModeDisabled? S3BackupMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BackupConfiguration")]
    public S3DestinationConfiguration? S3BackupConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataFormatConversionConfiguration")]
    public DataFormatConversionConfiguration? DataFormatConversionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamicPartitioningConfiguration")]
    public DynamicPartitioningConfiguration? DynamicPartitioningConfiguration { get; init; }

    /// <summary>
    /// Specify a file extension. It will override the default file extension
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileExtension")]
    public string? FileExtension { get; init; }

    /// <summary>
    /// The time zone you prefer. UTC is the default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomTimeZone")]
    public string? CustomTimeZone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
