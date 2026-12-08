using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record SchemaEvolutionConfiguration
{
    /// <summary>
    /// Specify whether you want to enable schema evolution. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
