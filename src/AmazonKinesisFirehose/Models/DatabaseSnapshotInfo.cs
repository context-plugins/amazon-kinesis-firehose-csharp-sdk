using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record DatabaseSnapshotInfo
{
    /// <summary>
    /// The identifier of the current snapshot of the table in source database endpoint. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully qualified name of the table in source database endpoint that Firehose reads. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("Table")]
    public required string Table
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the current snapshot is taken on the table. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("RequestTimestamp")]
    public required DateTimeOffset RequestTimestamp { get; init; }

    /// <summary>
    /// The principal that sent the request to take the current snapshot on the table. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("RequestedBy")]
    public required RequestedBy RequestedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the current snapshot of the table. Amazon Data Firehose is in preview release and is subject to change.
    /// </summary>
    [JsonPropertyName("Status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureDescription")]
    public FailureDescription? FailureDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
