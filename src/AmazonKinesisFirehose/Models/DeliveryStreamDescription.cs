using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record DeliveryStreamDescription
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
    /// The Amazon Resource Name (ARN) of the Firehose stream. For more information, see Amazon Resource Names (ARNs) and Amazon Web Services Service Namespaces.
    /// </summary>
    [JsonPropertyName("DeliveryStreamARN")]
    public required string DeliveryStreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the Firehose stream. If the status of a Firehose stream is CREATING_FAILED, this status doesn't change, and you can't invoke CreateDeliveryStream again on it. However, you can invoke the DeleteDeliveryStream operation to delete it.
    /// </summary>
    [JsonPropertyName("DeliveryStreamStatus")]
    public required DeliveryStreamStatus DeliveryStreamStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureDescription")]
    public FailureDescription? FailureDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryStreamEncryptionConfiguration")]
    public DeliveryStreamEncryptionConfiguration? DeliveryStreamEncryptionConfiguration { get; init; }

    /// <summary>
    /// The Firehose stream type. This can be one of the following values: DirectPut: Provider applications access the Firehose stream directly. KinesisStreamAsSource: The Firehose stream uses a Kinesis data stream as a source.
    /// </summary>
    [JsonPropertyName("DeliveryStreamType")]
    public required DeliveryStreamTypeDeliveryStreamDescription DeliveryStreamType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Each time the destination is updated for a Firehose stream, the version ID is changed, and the current version ID is required when updating the destination. This is so that the service knows it is applying the changes to the correct version of the delivery stream.
    /// </summary>
    [JsonPropertyName("VersionId")]
    public required string VersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the Firehose stream was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTimestamp")]
    public DateTimeOffset? CreateTimestamp { get; init; }

    /// <summary>
    /// The date and time that the Firehose stream was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTimestamp")]
    public DateTimeOffset? LastUpdateTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public SourceDescription? Source { get; init; }

    /// <summary>
    /// The destinations.
    /// </summary>
    [JsonPropertyName("Destinations")]
    public required IReadOnlyList<DestinationDescription> Destinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether there are more destinations available to list.
    /// </summary>
    [JsonPropertyName("HasMoreDestinations")]
    public required bool HasMoreDestinations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeliveryStreamDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeliveryStreamName.ValueEquals(other.DeliveryStreamName)
            && DeliveryStreamArn.ValueEquals(other.DeliveryStreamArn)
            && DeliveryStreamStatus.ValueEquals(other.DeliveryStreamStatus)
            && FailureDescription.ValueEquals(other.FailureDescription)
            && DeliveryStreamEncryptionConfiguration.ValueEquals(other.DeliveryStreamEncryptionConfiguration)
            && DeliveryStreamType.ValueEquals(other.DeliveryStreamType)
            && VersionId.ValueEquals(other.VersionId)
            && CreateTimestamp.ValueEquals(other.CreateTimestamp)
            && LastUpdateTimestamp.ValueEquals(other.LastUpdateTimestamp)
            && Source.ValueEquals(other.Source)
            && Destinations.ValueEquals(other.Destinations)
            && HasMoreDestinations.ValueEquals(other.HasMoreDestinations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeliveryStreamName);
        hash.AddValue(DeliveryStreamArn);
        hash.AddValue(DeliveryStreamStatus);
        hash.AddValue(FailureDescription);
        hash.AddValue(DeliveryStreamEncryptionConfiguration);
        hash.AddValue(DeliveryStreamType);
        hash.AddValue(VersionId);
        hash.AddValue(CreateTimestamp);
        hash.AddValue(LastUpdateTimestamp);
        hash.AddValue(Source);
        hash.AddValue(Destinations);
        hash.AddValue(HasMoreDestinations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
