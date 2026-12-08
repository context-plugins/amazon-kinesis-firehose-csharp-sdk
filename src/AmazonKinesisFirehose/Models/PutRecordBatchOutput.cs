using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record PutRecordBatchOutput
{
    /// <summary>
    /// The number of records that might have failed processing. This number might be greater than 0 even if the PutRecordBatch call succeeds. Check FailedPutCount to determine whether there are records that you need to resend.
    /// </summary>
    [JsonPropertyName("FailedPutCount")]
    public required int FailedPutCount { get; init; }

    /// <summary>
    /// Indicates whether server-side encryption (SSE) was enabled during this operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encrypted")]
    public bool? Encrypted { get; init; }

    /// <summary>
    /// The results array. For each record, the index of the response element is the same as the index used in the request array.
    /// </summary>
    [JsonPropertyName("RequestResponses")]
    public required IReadOnlyList<PutRecordBatchResponseEntry> RequestResponses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutRecordBatchOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FailedPutCount.ValueEquals(other.FailedPutCount)
            && Encrypted.ValueEquals(other.Encrypted)
            && RequestResponses.ValueEquals(other.RequestResponses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FailedPutCount);
        hash.AddValue(Encrypted);
        hash.AddValue(RequestResponses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
