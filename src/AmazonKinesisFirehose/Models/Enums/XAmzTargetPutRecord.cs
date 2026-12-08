using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutRecord>))]
public sealed class XAmzTargetPutRecord : OpenStringEnum<XAmzTargetPutRecord>
{
    private XAmzTargetPutRecord(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutRecord Firehose20150804PutRecord = new("Firehose_20150804.PutRecord");

    public TResult Match<TResult>(Func<TResult> onFirehose20150804PutRecord, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Firehose20150804PutRecord => onFirehose20150804PutRecord(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirehose20150804PutRecord, Action<string> otherwise)
    {
        if (this == Firehose20150804PutRecord) onFirehose20150804PutRecord();
        else otherwise(Value);
    }
}
