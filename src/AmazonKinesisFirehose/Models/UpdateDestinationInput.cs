using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record UpdateDestinationInput
{
    /// <summary>
    /// The name of the Firehose stream.
    /// </summary>
    [JsonPropertyName("DeliveryStreamName")]
    public required string DeliveryStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Obtain this value from the VersionId result of DeliveryStreamDescription. This value is required, and helps the service perform conditional operations. For example, if there is an interleaving update and this value is null, then the update destination fails. After the update is successful, the VersionId value is updated. The service then performs a merge of the old configuration with the new configuration.
    /// </summary>
    [JsonPropertyName("CurrentDeliveryStreamVersionId")]
    public required string CurrentDeliveryStreamVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the destination.
    /// </summary>
    [JsonPropertyName("DestinationId")]
    public required string DestinationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3DestinationUpdate")]
    public S3DestinationUpdate? S3DestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendedS3DestinationUpdate")]
    public ExtendedS3DestinationUpdate? ExtendedS3DestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftDestinationUpdate")]
    public RedshiftDestinationUpdate? RedshiftDestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchDestinationUpdate")]
    public ElasticsearchDestinationUpdate? ElasticsearchDestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonopensearchserviceDestinationUpdate")]
    public AmazonopensearchserviceDestinationUpdate? AmazonopensearchserviceDestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SplunkDestinationUpdate")]
    public SplunkDestinationUpdate? SplunkDestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpEndpointDestinationUpdate")]
    public HttpEndpointDestinationUpdate? HttpEndpointDestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonOpenSearchServerlessDestinationUpdate")]
    public AmazonOpenSearchServerlessDestinationUpdate? AmazonOpenSearchServerlessDestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnowflakeDestinationUpdate")]
    public SnowflakeDestinationUpdate? SnowflakeDestinationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IcebergDestinationUpdate")]
    public IcebergDestinationUpdate? IcebergDestinationUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
