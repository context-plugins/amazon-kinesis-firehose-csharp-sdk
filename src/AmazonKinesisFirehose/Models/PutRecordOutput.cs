using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record PutRecordOutput
{
    /// <summary>
    /// The ID of the record.
    /// </summary>
    [JsonPropertyName("RecordId")]
    public required string RecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether server-side encryption (SSE) was enabled during this operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encrypted")]
    public bool? Encrypted { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
