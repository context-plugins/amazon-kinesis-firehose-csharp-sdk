<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeliveryStreams — operations

Accessor: `client.DeliveryStreams` · Source: `src/AmazonKinesisFirehose/Api/DeliveryStreams.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDeliveryStream

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeliveryStream(CreateDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDeliveryStreamError>> CreateDeliveryStreamAsResult(CreateDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeliveryStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeliveryStreamRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/CreateDeliveryStreamRequest.cs` |
| `XAmzTarget` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTarget.cs` |
| `CreateDeliveryStreamError` | `src/AmazonKinesisFirehose/Errors/CreateDeliveryStreamError.cs` |

### DeleteDeliveryStream

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeliveryStream(DeleteDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDeliveryStreamError>> DeleteDeliveryStreamAsResult(DeleteDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeliveryStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeliveryStreamRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/DeleteDeliveryStreamRequest.cs` |
| `XAmzTargetDeleteDeliveryStream` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetDeleteDeliveryStream.cs` |
| `DeleteDeliveryStreamError` | `src/AmazonKinesisFirehose/Errors/DeleteDeliveryStreamError.cs` |

### DescribeDeliveryStream

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDeliveryStream(DescribeDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDeliveryStreamError>> DescribeDeliveryStreamAsResult(DescribeDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDeliveryStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDeliveryStreamRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/DescribeDeliveryStreamRequest.cs` |
| `XAmzTargetDescribeDeliveryStream` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetDescribeDeliveryStream.cs` |
| `DescribeDeliveryStreamError` | `src/AmazonKinesisFirehose/Errors/DescribeDeliveryStreamError.cs` |

### ListDeliveryStreams

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeliveryStreams(ListDeliveryStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> ListDeliveryStreamsAsResult(ListDeliveryStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListDeliveryStreamsRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/ListDeliveryStreamsRequest.cs` |
| `XAmzTargetListDeliveryStreams` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetListDeliveryStreams.cs` |

### PutRecord

- **Auth**: `options.Sigv4`
- **Signature**: `PutRecord(PutRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutRecordError>> PutRecordAsResult(PutRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRecordRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/PutRecordRequest.cs` |
| `XAmzTargetPutRecord` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetPutRecord.cs` |
| `PutRecordError` | `src/AmazonKinesisFirehose/Errors/PutRecordError.cs` |

### PutRecordBatch

- **Auth**: `options.Sigv4`
- **Signature**: `PutRecordBatch(PutRecordBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutRecordBatchError>> PutRecordBatchAsResult(PutRecordBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRecordBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRecordBatchRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/PutRecordBatchRequest.cs` |
| `XAmzTargetPutRecordBatch` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetPutRecordBatch.cs` |
| `PutRecordBatchError` | `src/AmazonKinesisFirehose/Errors/PutRecordBatchError.cs` |

### TagDeliveryStream

- **Auth**: `options.Sigv4`
- **Signature**: `TagDeliveryStream(TagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagDeliveryStreamError>> TagDeliveryStreamAsResult(TagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagDeliveryStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagDeliveryStreamRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/TagDeliveryStreamRequest.cs` |
| `XAmzTargetTagDeliveryStream` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetTagDeliveryStream.cs` |
| `TagDeliveryStreamError` | `src/AmazonKinesisFirehose/Errors/TagDeliveryStreamError.cs` |

### UntagDeliveryStream

- **Auth**: `options.Sigv4`
- **Signature**: `UntagDeliveryStream(UntagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagDeliveryStreamError>> UntagDeliveryStreamAsResult(UntagDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagDeliveryStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagDeliveryStreamRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/UntagDeliveryStreamRequest.cs` |
| `XAmzTargetUntagDeliveryStream` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetUntagDeliveryStream.cs` |
| `UntagDeliveryStreamError` | `src/AmazonKinesisFirehose/Errors/UntagDeliveryStreamError.cs` |

### UpdateDestination

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDestination(UpdateDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDestinationError>> UpdateDestinationAsResult(UpdateDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDestinationRequest` | `src/AmazonKinesisFirehose/Requests/DeliveryStreams/UpdateDestinationRequest.cs` |
| `XAmzTargetUpdateDestination` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetUpdateDestination.cs` |
| `UpdateDestinationError` | `src/AmazonKinesisFirehose/Errors/UpdateDestinationError.cs` |

