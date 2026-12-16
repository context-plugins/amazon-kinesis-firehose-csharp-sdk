# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonKinesisFirehoseClient](src/AmazonKinesisFirehose/AmazonKinesisFirehoseClient.cs)

## DeliveryStreams

> Source: [DeliveryStreams](src/AmazonKinesisFirehose/Api/DeliveryStreams.cs)

<details>
<summary><code>Task CreateDeliveryStream(CreateDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Firehose stream. By default, you can create up to 5,000 Firehose streams per Amazon Web Services Region. This is an asynchronous operation that immediately returns. The initial status of the Firehose stream is CREATING. After the Firehose stream is created, its status is ACTIVE and it now accepts data. If the Firehose stream creation fails, the status transitions to CREATING_FAILED. Attempts to send data to a delivery stream that is not in the ACTIVE state cause an exception. To check the state of a Firehose stream, use DescribeDeliveryStream. If the status of a Firehose stream is CREATING_FAILED, this status doesn't change, and you can't invoke CreateDeliveryStream again on it. However, you can invoke the DeleteDeliveryStream operation to delete it. A Firehose stream can be configured to receive records directly from providers using PutRecord or PutRecordBatch, or it can be configured to use an existing Kinesis stream as its source. To specify a Kinesis data stream as input, set the DeliveryStreamType parameter to KinesisStreamAsSource, and provide the Kinesis stream Amazon Resource Name (ARN) and role ARN in the KinesisStreamSourceConfiguration parameter. To create a Fi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.CreateDeliveryStream(new CreateDeliveryStreamRequest
    {
        XAmzTarget = XAmzTarget.Firehose20150804CreateDeliveryStream,
    });
}
catch (ApiException<CreateDeliveryStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.CreateDeliveryStreamAsResult(new CreateDeliveryStreamRequest
{
    XAmzTarget = XAmzTarget.Firehose20150804CreateDeliveryStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeliveryStreamRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/CreateDeliveryStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[CreateDeliveryStreamError](src/AmazonKinesisFirehose/Errors/CreateDeliveryStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDeliveryStreamError&gt;&gt; CreateDeliveryStreamAsResult(CreateDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDeliveryStream(DeleteDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Firehose stream and its data. You can delete a Firehose stream only if it is in one of the following states: ACTIVE, DELETING, CREATING_FAILED, or DELETING_FAILED. You can't delete a Firehose stream that is in the CREATING state. To check the state of a Firehose stream, use DescribeDeliveryStream. DeleteDeliveryStream is an asynchronous API. When an API request to DeleteDeliveryStream succeeds, the Firehose stream is marked for deletion, and it goes into the DELETING state.While the Firehose stream is in the DELETING state, the service might continue to accept records, but it doesn't make any guarantees with respect to delivering the data. Therefore, as a best practice, first stop any applications that are sending records before you delete a Firehose stream. Removal of a Firehose stream that is in the DELETING state is a low priority operation for the service. A stream may remain in the DELETING state for several minutes. Therefore, as a best practice, applications should not wait for streams in the DELETING state to be removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.DeleteDeliveryStream(new DeleteDeliveryStreamRequest
    {
        XAmzTarget = XAmzTargetDeleteDeliveryStream.Firehose20150804DeleteDeliveryStream,
    });
}
catch (ApiException<DeleteDeliveryStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.DeleteDeliveryStreamAsResult(new DeleteDeliveryStreamRequest
{
    XAmzTarget = XAmzTargetDeleteDeliveryStream.Firehose20150804DeleteDeliveryStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeliveryStreamRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/DeleteDeliveryStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[DeleteDeliveryStreamError](src/AmazonKinesisFirehose/Errors/DeleteDeliveryStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDeliveryStreamError&gt;&gt; DeleteDeliveryStreamAsResult(DeleteDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDeliveryStream(DescribeDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the specified Firehose stream and its status. For example, after your Firehose stream is created, call DescribeDeliveryStream to see whether the Firehose stream is ACTIVE and therefore ready for data to be sent to it. If the status of a Firehose stream is CREATING_FAILED, this status doesn't change, and you can't invoke CreateDeliveryStream again on it. However, you can invoke the DeleteDeliveryStream operation to delete it. If the status is DELETING_FAILED, you can force deletion by invoking DeleteDeliveryStream again but with DeleteDeliveryStreamInput$AllowForceDelete set to true.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.DescribeDeliveryStream(new DescribeDeliveryStreamRequest
    {
        XAmzTarget = XAmzTargetDescribeDeliveryStream.Firehose20150804DescribeDeliveryStream,
    });
}
catch (ApiException<DescribeDeliveryStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.DescribeDeliveryStreamAsResult(new DescribeDeliveryStreamRequest
{
    XAmzTarget = XAmzTargetDescribeDeliveryStream.Firehose20150804DescribeDeliveryStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDeliveryStreamRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/DescribeDeliveryStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[DescribeDeliveryStreamError](src/AmazonKinesisFirehose/Errors/DescribeDeliveryStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDeliveryStreamError&gt;&gt; DescribeDeliveryStreamAsResult(DescribeDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeliveryStreams(ListDeliveryStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your Firehose streams in alphabetical order of their names. The number of Firehose streams might be too large to return using a single call to ListDeliveryStreams. You can limit the number of Firehose streams returned, using the Limit parameter. To determine whether there are more delivery streams to list, check the value of HasMoreDeliveryStreams in the output. If there are more Firehose streams to list, you can request them by calling this operation again and setting the ExclusiveStartDeliveryStreamName parameter to the name of the last Firehose stream returned in the last call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.ListDeliveryStreams(new ListDeliveryStreamsRequest
    {
        XAmzTarget = XAmzTargetListDeliveryStreams.Firehose20150804ListDeliveryStreams,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.ListDeliveryStreamsAsResult(new ListDeliveryStreamsRequest
{
    XAmzTarget = XAmzTargetListDeliveryStreams.Firehose20150804ListDeliveryStreams,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeliveryStreamsRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/ListDeliveryStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonKinesisFirehose/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; ListDeliveryStreamsAsResult(ListDeliveryStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRecord(PutRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Writes a single data record into an Firehose stream. To write multiple data records into a Firehose stream, use PutRecordBatch. Applications using these operations are referred to as producers. By default, each Firehose stream can take in up to 2,000 transactions per second, 5,000 records per second, or 5 MB per second. If you use PutRecord and PutRecordBatch, the limits are an aggregate across these two operations for each Firehose stream. For more information about limits and how to request an increase, see Amazon Firehose Limits. Firehose accumulates and publishes a particular metric for a customer account in one minute intervals. It is possible that the bursts of incoming bytes/records ingested to a Firehose stream last only for a few seconds. Due to this, the actual spikes in the traffic might not be fully visible in the customer's 1 minute CloudWatch metrics. You must specify the name of the Firehose stream and the data record when using PutRecord. The data record consists of a data blob that can be up to 1,000 KiB in size, and any kind of data. For example, it can be a segment from a log file, geographic location data, website clickstream data, and so on. For multi record de

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.PutRecord(new PutRecordRequest
    {
        XAmzTarget = XAmzTargetPutRecord.Firehose20150804PutRecord,
    });
}
catch (ApiException<PutRecordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.PutRecordAsResult(new PutRecordRequest
{
    XAmzTarget = XAmzTargetPutRecord.Firehose20150804PutRecord,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRecordRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/PutRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[PutRecordError](src/AmazonKinesisFirehose/Errors/PutRecordError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutRecordError&gt;&gt; PutRecordAsResult(PutRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRecordBatch(PutRecordBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Writes multiple data records into a Firehose stream in a single call, which can achieve higher throughput per producer than when writing single records. To write single data records into a Firehose stream, use PutRecord. Applications using these operations are referred to as producers. Firehose accumulates and publishes a particular metric for a customer account in one minute intervals. It is possible that the bursts of incoming bytes/records ingested to a Firehose stream last only for a few seconds. Due to this, the actual spikes in the traffic might not be fully visible in the customer's 1 minute CloudWatch metrics. For information about service quota, see Amazon Firehose Quota. Each PutRecordBatch request supports up to 500 records. Each record in the request can be as large as 1,000 KB (before base64 encoding), up to a limit of 4 MB for the entire request. These limits cannot be changed. You must specify the name of the Firehose stream and the data record when using PutRecord. The data record consists of a data blob that can be up to 1,000 KB in size, and any kind of data. For example, it could be a segment from a log file, geographic location data, website clickstream data, an

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.PutRecordBatch(new PutRecordBatchRequest
    {
        XAmzTarget = XAmzTargetPutRecordBatch.Firehose20150804PutRecordBatch,
    });
}
catch (ApiException<PutRecordBatchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.PutRecordBatchAsResult(new PutRecordBatchRequest
{
    XAmzTarget = XAmzTargetPutRecordBatch.Firehose20150804PutRecordBatch,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRecordBatchRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/PutRecordBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[PutRecordBatchError](src/AmazonKinesisFirehose/Errors/PutRecordBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutRecordBatchError&gt;&gt; PutRecordBatchAsResult(PutRecordBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagDeliveryStream(TagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates tags for the specified Firehose stream. A tag is a key-value pair that you can define and assign to Amazon Web Services resources. If you specify a tag that already exists, the tag value is replaced with the value that you specify in the request. Tags are metadata. For example, you can add friendly names and descriptions or other types of information that can help you distinguish the Firehose stream. For more information about tags, see Using Cost Allocation Tags in the Amazon Web Services Billing and Cost Management User Guide. Each Firehose stream can have up to 50 tags. This operation has a limit of five transactions per second per account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.TagDeliveryStream(new TagDeliveryStreamRequest
    {
        XAmzTarget = XAmzTargetTagDeliveryStream.Firehose20150804TagDeliveryStream,
    });
}
catch (ApiException<TagDeliveryStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.TagDeliveryStreamAsResult(new TagDeliveryStreamRequest
{
    XAmzTarget = XAmzTargetTagDeliveryStream.Firehose20150804TagDeliveryStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagDeliveryStreamRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/TagDeliveryStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[TagDeliveryStreamError](src/AmazonKinesisFirehose/Errors/TagDeliveryStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagDeliveryStreamError&gt;&gt; TagDeliveryStreamAsResult(TagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagDeliveryStream(UntagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from the specified Firehose stream. Removed tags are deleted, and you can't recover them after this operation successfully completes. If you specify a tag that doesn't exist, the operation ignores it. This operation has a limit of five transactions per second per account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.UntagDeliveryStream(new UntagDeliveryStreamRequest
    {
        XAmzTarget = XAmzTargetUntagDeliveryStream.Firehose20150804UntagDeliveryStream,
    });
}
catch (ApiException<UntagDeliveryStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.UntagDeliveryStreamAsResult(new UntagDeliveryStreamRequest
{
    XAmzTarget = XAmzTargetUntagDeliveryStream.Firehose20150804UntagDeliveryStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagDeliveryStreamRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/UntagDeliveryStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[UntagDeliveryStreamError](src/AmazonKinesisFirehose/Errors/UntagDeliveryStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagDeliveryStreamError&gt;&gt; UntagDeliveryStreamAsResult(UntagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDestination(UpdateDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified destination of the specified Firehose stream. Use this operation to change the destination type (for example, to replace the Amazon S3 destination with Amazon Redshift) or change the parameters associated with a destination (for example, to change the bucket name of the Amazon S3 destination). The update might not occur immediately. The target Firehose stream remains active while the configurations are updated, so data writes to the Firehose stream can continue during this process. The updated configurations are usually effective within a few minutes. Switching between Amazon OpenSearch Service and other services is not supported. For an Amazon OpenSearch Service destination, you can only update to another Amazon OpenSearch Service destination. If the destination type is the same, Firehose merges the configuration parameters specified with the destination configuration that already exists on the delivery stream. If any of the parameters are not specified in the call, the existing values are retained. For example, in the Amazon S3 destination, if EncryptionConfiguration is not specified, then the existing EncryptionConfiguration is maintained on the destination

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryStreams.UpdateDestination(new UpdateDestinationRequest
    {
        XAmzTarget = XAmzTargetUpdateDestination.Firehose20150804UpdateDestination,
    });
}
catch (ApiException<UpdateDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryStreams.UpdateDestinationAsResult(new UpdateDestinationRequest
{
    XAmzTarget = XAmzTargetUpdateDestination.Firehose20150804UpdateDestination,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDestinationRequest](src/AmazonKinesisFirehose/Requests/DeliveryStreams/UpdateDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[UpdateDestinationError](src/AmazonKinesisFirehose/Errors/UpdateDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDestinationError&gt;&gt; UpdateDestinationAsResult(UpdateDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonKinesisFirehose/Api/Operations.cs)

<details>
<summary><code>Task ListTagsForDeliveryStream(ListTagsForDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for the specified Firehose stream. This operation has a limit of five transactions per second per account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForDeliveryStream(new ListTagsForDeliveryStreamRequest
    {
        XAmzTarget = XAmzTargetAmazonKinesisFirehoseOperationsApi.Firehose20150804ListTagsForDeliveryStream,
    });
}
catch (ApiException<ListTagsForDeliveryStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTagsForDeliveryStreamAsResult(new ListTagsForDeliveryStreamRequest
{
    XAmzTarget = XAmzTargetAmazonKinesisFirehoseOperationsApi.Firehose20150804ListTagsForDeliveryStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForDeliveryStreamRequest](src/AmazonKinesisFirehose/Requests/Operations/ListTagsForDeliveryStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[ListTagsForDeliveryStreamError](src/AmazonKinesisFirehose/Errors/ListTagsForDeliveryStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForDeliveryStreamError&gt;&gt; ListTagsForDeliveryStreamAsResult(ListTagsForDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartDeliveryStreamEncryption(StartDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables server-side encryption (SSE) for the Firehose stream. This operation is asynchronous. It returns immediately. When you invoke it, Firehose first sets the encryption status of the stream to ENABLING, and then to ENABLED. The encryption status of a Firehose stream is the Status property in DeliveryStreamEncryptionConfiguration. If the operation fails, the encryption status changes to ENABLING_FAILED. You can continue to read and write data to your Firehose stream while the encryption status is ENABLING, but the data is not encrypted. It can take up to 5 seconds after the encryption status changes to ENABLED before all records written to the Firehose stream are encrypted. To find out whether a record or a batch of records was encrypted, check the response elements PutRecordOutput$Encrypted and PutRecordBatchOutput$Encrypted, respectively. To check the encryption status of a Firehose stream, use DescribeDeliveryStream. Even if encryption is currently enabled for a Firehose stream, you can still invoke this operation on it to change the ARN of the CMK or both its type and ARN. If you invoke this method to change the CMK, and the old CMK is of type CUSTOMER_MANAGED_CMK, Firehose

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartDeliveryStreamEncryption(new StartDeliveryStreamEncryptionRequest
    {
        XAmzTarget = XAmzTargetStartDeliveryStreamEncryption.Firehose20150804StartDeliveryStreamEncryption,
    });
}
catch (ApiException<StartDeliveryStreamEncryptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartDeliveryStreamEncryptionAsResult(new StartDeliveryStreamEncryptionRequest
{
    XAmzTarget = XAmzTargetStartDeliveryStreamEncryption.Firehose20150804StartDeliveryStreamEncryption,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDeliveryStreamEncryptionRequest](src/AmazonKinesisFirehose/Requests/Operations/StartDeliveryStreamEncryptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[StartDeliveryStreamEncryptionError](src/AmazonKinesisFirehose/Errors/StartDeliveryStreamEncryptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartDeliveryStreamEncryptionError&gt;&gt; StartDeliveryStreamEncryptionAsResult(StartDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopDeliveryStreamEncryption(StopDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables server-side encryption (SSE) for the Firehose stream. This operation is asynchronous. It returns immediately. When you invoke it, Firehose first sets the encryption status of the stream to DISABLING, and then to DISABLED. You can continue to read and write data to your stream while its status is DISABLING. It can take up to 5 seconds after the encryption status changes to DISABLED before all records written to the Firehose stream are no longer subject to encryption. To find out whether a record or a batch of records was encrypted, check the response elements PutRecordOutput$Encrypted and PutRecordBatchOutput$Encrypted, respectively. To check the encryption state of a Firehose stream, use DescribeDeliveryStream. If SSE is enabled using a customer managed CMK and then you invoke StopDeliveryStreamEncryption, Firehose schedules the related KMS grant for retirement and then retires it after it ensures that it is finished delivering records to the destination. The StartDeliveryStreamEncryption and StopDeliveryStreamEncryption operations have a combined limit of 25 calls per Firehose stream per 24 hours. For example, you reach the limit if you call StartDeliveryStreamEncryption

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StopDeliveryStreamEncryption(new StopDeliveryStreamEncryptionRequest
    {
        XAmzTarget = XAmzTargetStopDeliveryStreamEncryption.Firehose20150804StopDeliveryStreamEncryption,
    });
}
catch (ApiException<StopDeliveryStreamEncryptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopDeliveryStreamEncryptionAsResult(new StopDeliveryStreamEncryptionRequest
{
    XAmzTarget = XAmzTargetStopDeliveryStreamEncryption.Firehose20150804StopDeliveryStreamEncryption,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDeliveryStreamEncryptionRequest](src/AmazonKinesisFirehose/Requests/Operations/StopDeliveryStreamEncryptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKinesisFirehose/Core/Exceptions/ApiException.cs)&lt;[StopDeliveryStreamEncryptionError](src/AmazonKinesisFirehose/Errors/StopDeliveryStreamEncryptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopDeliveryStreamEncryptionError&gt;&gt; StopDeliveryStreamEncryptionAsResult(StopDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

