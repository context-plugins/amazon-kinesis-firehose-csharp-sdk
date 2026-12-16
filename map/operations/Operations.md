<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonKinesisFirehose/Api/Operations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForDeliveryStream

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForDeliveryStream(ListTagsForDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForDeliveryStreamError>> ListTagsForDeliveryStreamAsResult(ListTagsForDeliveryStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForDeliveryStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForDeliveryStreamRequest` | `src/AmazonKinesisFirehose/Requests/Operations/ListTagsForDeliveryStreamRequest.cs` |
| `XAmzTargetAmazonKinesisFirehoseOperationsApi` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetAmazonKinesisFirehoseOperationsApi.cs` |
| `ListTagsForDeliveryStreamError` | `src/AmazonKinesisFirehose/Errors/ListTagsForDeliveryStreamError.cs` |

### StartDeliveryStreamEncryption

- **Auth**: `options.Sigv4`
- **Signature**: `StartDeliveryStreamEncryption(StartDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartDeliveryStreamEncryptionError>> StartDeliveryStreamEncryptionAsResult(StartDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDeliveryStreamEncryptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDeliveryStreamEncryptionRequest` | `src/AmazonKinesisFirehose/Requests/Operations/StartDeliveryStreamEncryptionRequest.cs` |
| `XAmzTargetStartDeliveryStreamEncryption` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetStartDeliveryStreamEncryption.cs` |
| `StartDeliveryStreamEncryptionError` | `src/AmazonKinesisFirehose/Errors/StartDeliveryStreamEncryptionError.cs` |

### StopDeliveryStreamEncryption

- **Auth**: `options.Sigv4`
- **Signature**: `StopDeliveryStreamEncryption(StopDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopDeliveryStreamEncryptionError>> StopDeliveryStreamEncryptionAsResult(StopDeliveryStreamEncryptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDeliveryStreamEncryptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDeliveryStreamEncryptionRequest` | `src/AmazonKinesisFirehose/Requests/Operations/StopDeliveryStreamEncryptionRequest.cs` |
| `XAmzTargetStopDeliveryStreamEncryption` | `src/AmazonKinesisFirehose/Models/Enums/XAmzTargetStopDeliveryStreamEncryption.cs` |
| `StopDeliveryStreamEncryptionError` | `src/AmazonKinesisFirehose/Errors/StopDeliveryStreamEncryptionError.cs` |

