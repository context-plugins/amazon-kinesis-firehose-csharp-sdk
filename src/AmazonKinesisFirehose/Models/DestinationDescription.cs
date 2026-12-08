using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record DestinationDescription
{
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
    [JsonPropertyName("S3DestinationDescription")]
    public S3DestinationDescription? S3DestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendedS3DestinationDescription")]
    public ExtendedS3DestinationDescription? ExtendedS3DestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftDestinationDescription")]
    public RedshiftDestinationDescription? RedshiftDestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchDestinationDescription")]
    public ElasticsearchDestinationDescription? ElasticsearchDestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonopensearchserviceDestinationDescription")]
    public AmazonopensearchserviceDestinationDescription? AmazonopensearchserviceDestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SplunkDestinationDescription")]
    public SplunkDestinationDescription? SplunkDestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpEndpointDestinationDescription")]
    public HttpEndpointDestinationDescription? HttpEndpointDestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnowflakeDestinationDescription")]
    public SnowflakeDestinationDescription? SnowflakeDestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonOpenSearchServerlessDestinationDescription")]
    public AmazonOpenSearchServerlessDestinationDescription? AmazonOpenSearchServerlessDestinationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IcebergDestinationDescription")]
    public IcebergDestinationDescription? IcebergDestinationDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
