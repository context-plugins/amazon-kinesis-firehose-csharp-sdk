using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record EncryptionConfiguration
{
    /// <summary>
    /// Specifically override existing encryption information to ensure that no encryption is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NoEncryptionConfig")]
    public NoEncryptionConfig? NoEncryptionConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KMSEncryptionConfig")]
    public KmsEncryptionConfig? KmsEncryptionConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
