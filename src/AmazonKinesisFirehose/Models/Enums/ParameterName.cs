using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The name of the parameter. Currently the following default values are supported: 3 for NumberOfRetries and 60 for the BufferIntervalInSeconds. The BufferSizeInMBs ranges between 0.2 MB and up to 3MB. The default buffering hint is 1MB for all destinations, except Splunk. For Splunk, the default buffering hint is 256 KB.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParameterName>))]
public sealed class ParameterName : OpenStringEnum<ParameterName>
{
    private ParameterName(string value) : base(value)
    {
    }

    public static readonly ParameterName LambdaArn = new("LambdaArn");

    public static readonly ParameterName NumberOfRetries = new("NumberOfRetries");

    public static readonly ParameterName MetadataExtractionQuery = new("MetadataExtractionQuery");

    public static readonly ParameterName JsonParsingEngine = new("JsonParsingEngine");

    public static readonly ParameterName RoleArn = new("RoleArn");

    public static readonly ParameterName BufferSizeInMBs = new("BufferSizeInMBs");

    public static readonly ParameterName BufferIntervalInSeconds = new("BufferIntervalInSeconds");

    public static readonly ParameterName SubRecordType = new("SubRecordType");

    public static readonly ParameterName Delimiter = new("Delimiter");

    public static readonly ParameterName CompressionFormat = new("CompressionFormat");

    public static readonly ParameterName DataMessageExtraction = new("DataMessageExtraction");

    public TResult Match<TResult>(Func<TResult> onLambdaArn,
        Func<TResult> onNumberOfRetries,
        Func<TResult> onMetadataExtractionQuery,
        Func<TResult> onJsonParsingEngine,
        Func<TResult> onRoleArn,
        Func<TResult> onBufferSizeInMBs,
        Func<TResult> onBufferIntervalInSeconds,
        Func<TResult> onSubRecordType,
        Func<TResult> onDelimiter,
        Func<TResult> onCompressionFormat,
        Func<TResult> onDataMessageExtraction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LambdaArn => onLambdaArn(),
            _ when this == NumberOfRetries => onNumberOfRetries(),
            _ when this == MetadataExtractionQuery => onMetadataExtractionQuery(),
            _ when this == JsonParsingEngine => onJsonParsingEngine(),
            _ when this == RoleArn => onRoleArn(),
            _ when this == BufferSizeInMBs => onBufferSizeInMBs(),
            _ when this == BufferIntervalInSeconds => onBufferIntervalInSeconds(),
            _ when this == SubRecordType => onSubRecordType(),
            _ when this == Delimiter => onDelimiter(),
            _ when this == CompressionFormat => onCompressionFormat(),
            _ when this == DataMessageExtraction => onDataMessageExtraction(),
            _ => otherwise(Value)
        };

    public void Match(Action onLambdaArn,
        Action onNumberOfRetries,
        Action onMetadataExtractionQuery,
        Action onJsonParsingEngine,
        Action onRoleArn,
        Action onBufferSizeInMBs,
        Action onBufferIntervalInSeconds,
        Action onSubRecordType,
        Action onDelimiter,
        Action onCompressionFormat,
        Action onDataMessageExtraction,
        Action<string> otherwise)
    {
        if (this == LambdaArn) onLambdaArn();
        else if (this == NumberOfRetries) onNumberOfRetries();
        else if (this == MetadataExtractionQuery) onMetadataExtractionQuery();
        else if (this == JsonParsingEngine) onJsonParsingEngine();
        else if (this == RoleArn) onRoleArn();
        else if (this == BufferSizeInMBs) onBufferSizeInMBs();
        else if (this == BufferIntervalInSeconds) onBufferIntervalInSeconds();
        else if (this == SubRecordType) onSubRecordType();
        else if (this == Delimiter) onDelimiter();
        else if (this == CompressionFormat) onCompressionFormat();
        else if (this == DataMessageExtraction) onDataMessageExtraction();
        else otherwise(Value);
    }
}
