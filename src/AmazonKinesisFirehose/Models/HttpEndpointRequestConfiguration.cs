using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record HttpEndpointRequestConfiguration
{
    /// <summary>
    /// Firehose uses the content encoding to compress the body of a request before sending the request to the destination. For more information, see Content-Encoding in MDN Web Docs, the official Mozilla documentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentEncoding")]
    public ContentEncoding? ContentEncoding { get; init; }

    /// <summary>
    /// Describes the metadata sent to the HTTP endpoint destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommonAttributes")]
    public IReadOnlyList<HttpEndpointCommonAttribute>? CommonAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HttpEndpointRequestConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContentEncoding.ValueEquals(other.ContentEncoding)
            && CommonAttributes.ValueEquals(other.CommonAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContentEncoding);
        hash.AddValue(CommonAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
