using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record CreateDeliveryStreamInput
{
    /// <summary>
    /// The name of the Firehose stream. This name must be unique per Amazon Web Services account in the same Amazon Web Services Region. If the Firehose streams are in different accounts or different Regions, you can have multiple Firehose streams with the same name.
    /// </summary>
    [JsonPropertyName("DeliveryStreamName")]
    public required string DeliveryStreamName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Firehose stream type. This parameter can be one of the following values: DirectPut: Provider applications access the Firehose stream directly. KinesisStreamAsSource: The Firehose stream uses a Kinesis data stream as a source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryStreamType")]
    public DeliveryStreamType? DeliveryStreamType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectPutSourceConfiguration")]
    public DirectPutSourceConfiguration? DirectPutSourceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamSourceConfiguration")]
    public KinesisStreamSourceConfiguration? KinesisStreamSourceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryStreamEncryptionConfigurationInput")]
    public DeliveryStreamEncryptionConfigurationInput? DeliveryStreamEncryptionConfigurationInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3DestinationConfiguration")]
    public S3DestinationConfiguration? S3DestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendedS3DestinationConfiguration")]
    public ExtendedS3DestinationConfiguration? ExtendedS3DestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftDestinationConfiguration")]
    public RedshiftDestinationConfiguration? RedshiftDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchDestinationConfiguration")]
    public ElasticsearchDestinationConfiguration? ElasticsearchDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonopensearchserviceDestinationConfiguration")]
    public AmazonopensearchserviceDestinationConfiguration? AmazonopensearchserviceDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SplunkDestinationConfiguration")]
    public SplunkDestinationConfiguration? SplunkDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpEndpointDestinationConfiguration")]
    public HttpEndpointDestinationConfiguration? HttpEndpointDestinationConfiguration { get; init; }

    /// <summary>
    /// A set of tags to assign to the Firehose stream. A tag is a key-value pair that you can define and assign to Amazon Web Services resources. Tags are metadata. For example, you can add friendly names and descriptions or other types of information that can help you distinguish the Firehose stream. For more information about tags, see Using Cost Allocation Tags in the Amazon Web Services Billing and Cost Management User Guide. You can specify up to 50 tags when creating a Firehose stream. If you specify tags in the CreateDeliveryStream action, Amazon Data Firehose performs an additional authorizat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonOpenSearchServerlessDestinationConfiguration")]
    public AmazonOpenSearchServerlessDestinationConfiguration? AmazonOpenSearchServerlessDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MSKSourceConfiguration")]
    public MskSourceConfiguration? MskSourceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnowflakeDestinationConfiguration")]
    public SnowflakeDestinationConfiguration? SnowflakeDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IcebergDestinationConfiguration")]
    public IcebergDestinationConfiguration? IcebergDestinationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseSourceConfiguration")]
    public DatabaseSourceConfiguration? DatabaseSourceConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDeliveryStreamInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeliveryStreamName.ValueEquals(other.DeliveryStreamName)
            && DeliveryStreamType.ValueEquals(other.DeliveryStreamType)
            && DirectPutSourceConfiguration.ValueEquals(other.DirectPutSourceConfiguration)
            && KinesisStreamSourceConfiguration.ValueEquals(other.KinesisStreamSourceConfiguration)
            && DeliveryStreamEncryptionConfigurationInput.ValueEquals(other.DeliveryStreamEncryptionConfigurationInput)
            && S3DestinationConfiguration.ValueEquals(other.S3DestinationConfiguration)
            && ExtendedS3DestinationConfiguration.ValueEquals(other.ExtendedS3DestinationConfiguration)
            && RedshiftDestinationConfiguration.ValueEquals(other.RedshiftDestinationConfiguration)
            && ElasticsearchDestinationConfiguration.ValueEquals(other.ElasticsearchDestinationConfiguration)
            && AmazonopensearchserviceDestinationConfiguration.ValueEquals(
                other.AmazonopensearchserviceDestinationConfiguration)
            && SplunkDestinationConfiguration.ValueEquals(other.SplunkDestinationConfiguration)
            && HttpEndpointDestinationConfiguration.ValueEquals(other.HttpEndpointDestinationConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AmazonOpenSearchServerlessDestinationConfiguration.ValueEquals(
                other.AmazonOpenSearchServerlessDestinationConfiguration)
            && MskSourceConfiguration.ValueEquals(other.MskSourceConfiguration)
            && SnowflakeDestinationConfiguration.ValueEquals(other.SnowflakeDestinationConfiguration)
            && IcebergDestinationConfiguration.ValueEquals(other.IcebergDestinationConfiguration)
            && DatabaseSourceConfiguration.ValueEquals(other.DatabaseSourceConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeliveryStreamName);
        hash.AddValue(DeliveryStreamType);
        hash.AddValue(DirectPutSourceConfiguration);
        hash.AddValue(KinesisStreamSourceConfiguration);
        hash.AddValue(DeliveryStreamEncryptionConfigurationInput);
        hash.AddValue(S3DestinationConfiguration);
        hash.AddValue(ExtendedS3DestinationConfiguration);
        hash.AddValue(RedshiftDestinationConfiguration);
        hash.AddValue(ElasticsearchDestinationConfiguration);
        hash.AddValue(AmazonopensearchserviceDestinationConfiguration);
        hash.AddValue(SplunkDestinationConfiguration);
        hash.AddValue(HttpEndpointDestinationConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AmazonOpenSearchServerlessDestinationConfiguration);
        hash.AddValue(MskSourceConfiguration);
        hash.AddValue(SnowflakeDestinationConfiguration);
        hash.AddValue(IcebergDestinationConfiguration);
        hash.AddValue(DatabaseSourceConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
