using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record FailureDescription
{
    /// <summary>
    /// The type of error that caused the failure.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeFailureDescription Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A message providing details about the error that caused the failure.
    /// </summary>
    [JsonPropertyName("Details")]
    public required string Details
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
