using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The type of processor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum RecordDeAggregation = new("RecordDeAggregation");

    public static readonly TypeEnum Decompression = new("Decompression");

    public static readonly TypeEnum CloudWatchLogProcessing = new("CloudWatchLogProcessing");

    public static readonly TypeEnum Lambda = new("Lambda");

    public static readonly TypeEnum MetadataExtraction = new("MetadataExtraction");

    public static readonly TypeEnum AppendDelimiterToRecord = new("AppendDelimiterToRecord");

    public TResult Match<TResult>(Func<TResult> onRecordDeAggregation,
        Func<TResult> onDecompression,
        Func<TResult> onCloudWatchLogProcessing,
        Func<TResult> onLambda,
        Func<TResult> onMetadataExtraction,
        Func<TResult> onAppendDelimiterToRecord,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RecordDeAggregation => onRecordDeAggregation(),
            _ when this == Decompression => onDecompression(),
            _ when this == CloudWatchLogProcessing => onCloudWatchLogProcessing(),
            _ when this == Lambda => onLambda(),
            _ when this == MetadataExtraction => onMetadataExtraction(),
            _ when this == AppendDelimiterToRecord => onAppendDelimiterToRecord(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecordDeAggregation,
        Action onDecompression,
        Action onCloudWatchLogProcessing,
        Action onLambda,
        Action onMetadataExtraction,
        Action onAppendDelimiterToRecord,
        Action<string> otherwise)
    {
        if (this == RecordDeAggregation) onRecordDeAggregation();
        else if (this == Decompression) onDecompression();
        else if (this == CloudWatchLogProcessing) onCloudWatchLogProcessing();
        else if (this == Lambda) onLambda();
        else if (this == MetadataExtraction) onMetadataExtraction();
        else if (this == AppendDelimiterToRecord) onAppendDelimiterToRecord();
        else otherwise(Value);
    }
}
