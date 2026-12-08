using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Models;

public record DatabaseSourceAuthenticationConfiguration
{
    [JsonPropertyName("SecretsManagerConfiguration")]
    public required SecretsManagerConfiguration SecretsManagerConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
