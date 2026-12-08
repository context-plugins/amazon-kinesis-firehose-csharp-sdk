using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutRecordBatch>))]
public sealed class XAmzTargetPutRecordBatch : OpenStringEnum<XAmzTargetPutRecordBatch>
{
    private XAmzTargetPutRecordBatch(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutRecordBatch Firehose20150804PutRecordBatch = new(
        "Firehose_20150804.PutRecordBatch");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804PutRecordBatch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804PutRecordBatch => onFirehose20150804PutRecordBatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804PutRecordBatch, Action<string> otherwise)
    {
        if (this == Firehose20150804PutRecordBatch) onFirehose20150804PutRecordBatch();
        else otherwise(Value);
    }
}
