using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record ListDeliveryStreamsOutput
{
    /// <summary>
    /// The names of the Firehose streams.
    /// </summary>
    [JsonPropertyName("DeliveryStreamNames")]
    public required IReadOnlyList<string> DeliveryStreamNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether there are more Firehose streams available to list.
    /// </summary>
    [JsonPropertyName("HasMoreDeliveryStreams")]
    public required bool HasMoreDeliveryStreams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDeliveryStreamsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeliveryStreamNames.ValueEquals(other.DeliveryStreamNames)
            && HasMoreDeliveryStreams.ValueEquals(other.HasMoreDeliveryStreams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeliveryStreamNames);
        hash.AddValue(HasMoreDeliveryStreams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
