using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record PutRecordBatchResponseEntry
{
    /// <summary>
    /// The ID of the record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordId")]
    public string? RecordId { get; init; }

    /// <summary>
    /// The error code for an individual record result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// The error message for an individual record result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
