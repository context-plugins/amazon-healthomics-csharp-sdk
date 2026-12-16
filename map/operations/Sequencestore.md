<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sequencestore — operations

Accessor: `client.Sequencestore` · Source: `src/AmazonHealthomics/Api/Sequencestore.cs` · 22 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AbortMultipartReadSetUpload

- **Auth**: `options.Sigv4`
- **Signature**: `AbortMultipartReadSetUpload(AbortMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`, `UploadId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AbortMultipartReadSetUploadError>> AbortMultipartReadSetUploadAsResult(AbortMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AbortMultipartReadSetUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AbortMultipartReadSetUploadRequest` | `src/AmazonHealthomics/Requests/Sequencestore/AbortMultipartReadSetUploadRequest.cs` |
| `AbortMultipartReadSetUploadError` | `src/AmazonHealthomics/Errors/AbortMultipartReadSetUploadError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### BatchDeleteReadSet

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteReadSet(BatchDeleteReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Returns**: `BatchDeleteReadSetResponse`
- **Result**: `Task<ApiResult<BatchDeleteReadSetResponse, BatchDeleteReadSetError>> BatchDeleteReadSetAsResult(BatchDeleteReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteReadSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteReadSetRequest` | `src/AmazonHealthomics/Requests/Sequencestore/BatchDeleteReadSetRequest.cs` |
| `SequencestoreReadsetBatchDeleteRequest` | `src/AmazonHealthomics/Models/SequencestoreReadsetBatchDeleteRequest.cs` |
| `BatchDeleteReadSetResponse` | `src/AmazonHealthomics/Models/BatchDeleteReadSetResponse.cs` |
| `BatchDeleteReadSetError` | `src/AmazonHealthomics/Errors/BatchDeleteReadSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### CompleteMultipartReadSetUpload

- **Auth**: `options.Sigv4`
- **Signature**: `CompleteMultipartReadSetUpload(CompleteMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`, `UploadId`
- **Returns**: `CompleteMultipartReadSetUploadResponse`
- **Result**: `Task<ApiResult<CompleteMultipartReadSetUploadResponse, CompleteMultipartReadSetUploadError>> CompleteMultipartReadSetUploadAsResult(CompleteMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteMultipartReadSetUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteMultipartReadSetUploadRequest` | `src/AmazonHealthomics/Requests/Sequencestore/CompleteMultipartReadSetUploadRequest.cs` |
| `SequencestoreUploadCompleteRequest` | `src/AmazonHealthomics/Models/SequencestoreUploadCompleteRequest.cs` |
| `CompleteMultipartReadSetUploadResponse` | `src/AmazonHealthomics/Models/CompleteMultipartReadSetUploadResponse.cs` |
| `CompleteMultipartReadSetUploadError` | `src/AmazonHealthomics/Errors/CompleteMultipartReadSetUploadError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### CreateMultipartReadSetUpload

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMultipartReadSetUpload(CreateMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Returns**: `CreateMultipartReadSetUploadResponse`
- **Result**: `Task<ApiResult<CreateMultipartReadSetUploadResponse, CreateMultipartReadSetUploadError>> CreateMultipartReadSetUploadAsResult(CreateMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMultipartReadSetUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMultipartReadSetUploadRequest` | `src/AmazonHealthomics/Requests/Sequencestore/CreateMultipartReadSetUploadRequest.cs` |
| `SequencestoreUploadRequest` | `src/AmazonHealthomics/Models/SequencestoreUploadRequest.cs` |
| `CreateMultipartReadSetUploadResponse` | `src/AmazonHealthomics/Models/CreateMultipartReadSetUploadResponse.cs` |
| `CreateMultipartReadSetUploadError` | `src/AmazonHealthomics/Errors/CreateMultipartReadSetUploadError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### CreateSequenceStore

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSequenceStore(CreateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSequenceStoreResponse`
- **Result**: `Task<ApiResult<CreateSequenceStoreResponse, CreateSequenceStoreError>> CreateSequenceStoreAsResult(CreateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSequenceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSequenceStoreRequest` | `src/AmazonHealthomics/Requests/Sequencestore/CreateSequenceStoreRequest.cs` |
| `SequencestoreRequest` | `src/AmazonHealthomics/Models/SequencestoreRequest.cs` |
| `CreateSequenceStoreResponse` | `src/AmazonHealthomics/Models/CreateSequenceStoreResponse.cs` |
| `CreateSequenceStoreError` | `src/AmazonHealthomics/Errors/CreateSequenceStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteSequenceStore

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSequenceStore(DeleteSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSequenceStoreError>> DeleteSequenceStoreAsResult(DeleteSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSequenceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSequenceStoreRequest` | `src/AmazonHealthomics/Requests/Sequencestore/DeleteSequenceStoreRequest.cs` |
| `DeleteSequenceStoreError` | `src/AmazonHealthomics/Errors/DeleteSequenceStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReadSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetReadSet(GetReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `SequenceStoreId`, `PartNumber`
- **Query params (wire ← C#)**: `partNumber` ← `PartNumber`, `file` ← `File`
- **Returns**: `GetReadSetResponse`
- **Result**: `Task<ApiResult<GetReadSetResponse, GetReadSetError>> GetReadSetAsResult(GetReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReadSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRangeNotSatisfiableException([NotNullWhen(true)] out RangeNotSatisfiableException? value)` [416] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReadSetRequest` | `src/AmazonHealthomics/Requests/Sequencestore/GetReadSetRequest.cs` |
| `GetReadSetResponse` | `src/AmazonHealthomics/Models/GetReadSetResponse.cs` |
| `GetReadSetError` | `src/AmazonHealthomics/Errors/GetReadSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `RangeNotSatisfiableException` | `src/AmazonHealthomics/Models/RangeNotSatisfiableException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReadSetActivationJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetReadSetActivationJob(GetReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `SequenceStoreId`
- **Returns**: `GetReadSetActivationJobResponse`
- **Result**: `Task<ApiResult<GetReadSetActivationJobResponse, GetReadSetActivationJobError>> GetReadSetActivationJobAsResult(GetReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReadSetActivationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReadSetActivationJobRequest` | `src/AmazonHealthomics/Requests/Sequencestore/GetReadSetActivationJobRequest.cs` |
| `GetReadSetActivationJobResponse` | `src/AmazonHealthomics/Models/GetReadSetActivationJobResponse.cs` |
| `GetReadSetActivationJobError` | `src/AmazonHealthomics/Errors/GetReadSetActivationJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReadSetExportJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetReadSetExportJob(GetReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`, `Id`
- **Returns**: `GetReadSetExportJobResponse`
- **Result**: `Task<ApiResult<GetReadSetExportJobResponse, GetReadSetExportJobError>> GetReadSetExportJobAsResult(GetReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReadSetExportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReadSetExportJobRequest` | `src/AmazonHealthomics/Requests/Sequencestore/GetReadSetExportJobRequest.cs` |
| `GetReadSetExportJobResponse` | `src/AmazonHealthomics/Models/GetReadSetExportJobResponse.cs` |
| `GetReadSetExportJobError` | `src/AmazonHealthomics/Errors/GetReadSetExportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReadSetImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetReadSetImportJob(GetReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `SequenceStoreId`
- **Returns**: `GetReadSetImportJobResponse`
- **Result**: `Task<ApiResult<GetReadSetImportJobResponse, GetReadSetImportJobError>> GetReadSetImportJobAsResult(GetReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReadSetImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReadSetImportJobRequest` | `src/AmazonHealthomics/Requests/Sequencestore/GetReadSetImportJobRequest.cs` |
| `GetReadSetImportJobResponse` | `src/AmazonHealthomics/Models/GetReadSetImportJobResponse.cs` |
| `GetReadSetImportJobError` | `src/AmazonHealthomics/Errors/GetReadSetImportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReadSetMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetReadSetMetadata(GetReadSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `SequenceStoreId`
- **Returns**: `GetReadSetMetadataResponse`
- **Result**: `Task<ApiResult<GetReadSetMetadataResponse, GetReadSetMetadataError>> GetReadSetMetadataAsResult(GetReadSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReadSetMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReadSetMetadataRequest` | `src/AmazonHealthomics/Requests/Sequencestore/GetReadSetMetadataRequest.cs` |
| `GetReadSetMetadataResponse` | `src/AmazonHealthomics/Models/GetReadSetMetadataResponse.cs` |
| `GetReadSetMetadataError` | `src/AmazonHealthomics/Errors/GetReadSetMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetSequenceStore

- **Auth**: `options.Sigv4`
- **Signature**: `GetSequenceStore(GetSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetSequenceStoreResponse`
- **Result**: `Task<ApiResult<GetSequenceStoreResponse, GetSequenceStoreError>> GetSequenceStoreAsResult(GetSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSequenceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSequenceStoreRequest` | `src/AmazonHealthomics/Requests/Sequencestore/GetSequenceStoreRequest.cs` |
| `GetSequenceStoreResponse` | `src/AmazonHealthomics/Models/GetSequenceStoreResponse.cs` |
| `GetSequenceStoreError` | `src/AmazonHealthomics/Errors/GetSequenceStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListMultipartReadSetUploads

- **Auth**: `options.Sigv4`
- **Signature**: `ListMultipartReadSetUploads(ListMultipartReadSetUploadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMultipartReadSetUploadsResponse`
- **Result**: `Task<ApiResult<ListMultipartReadSetUploadsResponse, ListMultipartReadSetUploadsError>> ListMultipartReadSetUploadsAsResult(ListMultipartReadSetUploadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMultipartReadSetUploadsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMultipartReadSetUploadsRequest` | `src/AmazonHealthomics/Requests/Sequencestore/ListMultipartReadSetUploadsRequest.cs` |
| `ListMultipartReadSetUploadsResponse` | `src/AmazonHealthomics/Models/ListMultipartReadSetUploadsResponse.cs` |
| `ListMultipartReadSetUploadsError` | `src/AmazonHealthomics/Errors/ListMultipartReadSetUploadsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReadSetActivationJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListReadSetActivationJobs(ListReadSetActivationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReadSetActivationJobsResponse`
- **Result**: `Task<ApiResult<ListReadSetActivationJobsResponse, ListReadSetActivationJobsError>> ListReadSetActivationJobsAsResult(ListReadSetActivationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReadSetActivationJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReadSetActivationJobsRequest` | `src/AmazonHealthomics/Requests/Sequencestore/ListReadSetActivationJobsRequest.cs` |
| `SequencestoreActivationjobsRequest` | `src/AmazonHealthomics/Models/SequencestoreActivationjobsRequest.cs` |
| `ListReadSetActivationJobsResponse` | `src/AmazonHealthomics/Models/ListReadSetActivationJobsResponse.cs` |
| `ListReadSetActivationJobsError` | `src/AmazonHealthomics/Errors/ListReadSetActivationJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReadSetExportJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListReadSetExportJobs(ListReadSetExportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReadSetExportJobsResponse`
- **Result**: `Task<ApiResult<ListReadSetExportJobsResponse, ListReadSetExportJobsError>> ListReadSetExportJobsAsResult(ListReadSetExportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReadSetExportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReadSetExportJobsRequest` | `src/AmazonHealthomics/Requests/Sequencestore/ListReadSetExportJobsRequest.cs` |
| `SequencestoreExportjobsRequest` | `src/AmazonHealthomics/Models/SequencestoreExportjobsRequest.cs` |
| `ListReadSetExportJobsResponse` | `src/AmazonHealthomics/Models/ListReadSetExportJobsResponse.cs` |
| `ListReadSetExportJobsError` | `src/AmazonHealthomics/Errors/ListReadSetExportJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReadSetImportJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListReadSetImportJobs(ListReadSetImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReadSetImportJobsResponse`
- **Result**: `Task<ApiResult<ListReadSetImportJobsResponse, ListReadSetImportJobsError>> ListReadSetImportJobsAsResult(ListReadSetImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReadSetImportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReadSetImportJobsRequest` | `src/AmazonHealthomics/Requests/Sequencestore/ListReadSetImportJobsRequest.cs` |
| `SequencestoreImportjobsRequest` | `src/AmazonHealthomics/Models/SequencestoreImportjobsRequest.cs` |
| `ListReadSetImportJobsResponse` | `src/AmazonHealthomics/Models/ListReadSetImportJobsResponse.cs` |
| `ListReadSetImportJobsError` | `src/AmazonHealthomics/Errors/ListReadSetImportJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReadSetUploadParts

- **Auth**: `options.Sigv4`
- **Signature**: `ListReadSetUploadParts(ListReadSetUploadPartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`, `UploadId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReadSetUploadPartsResponse`
- **Result**: `Task<ApiResult<ListReadSetUploadPartsResponse, ListReadSetUploadPartsError>> ListReadSetUploadPartsAsResult(ListReadSetUploadPartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReadSetUploadPartsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReadSetUploadPartsRequest` | `src/AmazonHealthomics/Requests/Sequencestore/ListReadSetUploadPartsRequest.cs` |
| `SequencestoreUploadPartsRequest` | `src/AmazonHealthomics/Models/SequencestoreUploadPartsRequest.cs` |
| `ListReadSetUploadPartsResponse` | `src/AmazonHealthomics/Models/ListReadSetUploadPartsResponse.cs` |
| `ListReadSetUploadPartsError` | `src/AmazonHealthomics/Errors/ListReadSetUploadPartsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReadSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListReadSets(ListReadSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReadSetsResponse`
- **Result**: `Task<ApiResult<ListReadSetsResponse, ListReadSetsError>> ListReadSetsAsResult(ListReadSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReadSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReadSetsRequest` | `src/AmazonHealthomics/Requests/Sequencestore/ListReadSetsRequest.cs` |
| `SequencestoreReadsetsRequest` | `src/AmazonHealthomics/Models/SequencestoreReadsetsRequest.cs` |
| `ListReadSetsResponse` | `src/AmazonHealthomics/Models/ListReadSetsResponse.cs` |
| `ListReadSetsError` | `src/AmazonHealthomics/Errors/ListReadSetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### StartReadSetActivationJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartReadSetActivationJob(StartReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Returns**: `StartReadSetActivationJobResponse`
- **Result**: `Task<ApiResult<StartReadSetActivationJobResponse, StartReadSetActivationJobError>> StartReadSetActivationJobAsResult(StartReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReadSetActivationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReadSetActivationJobRequest` | `src/AmazonHealthomics/Requests/Sequencestore/StartReadSetActivationJobRequest.cs` |
| `SequencestoreActivationjobRequest` | `src/AmazonHealthomics/Models/SequencestoreActivationjobRequest.cs` |
| `StartReadSetActivationJobResponse` | `src/AmazonHealthomics/Models/StartReadSetActivationJobResponse.cs` |
| `StartReadSetActivationJobError` | `src/AmazonHealthomics/Errors/StartReadSetActivationJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### StartReadSetExportJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartReadSetExportJob(StartReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Returns**: `StartReadSetExportJobResponse`
- **Result**: `Task<ApiResult<StartReadSetExportJobResponse, StartReadSetExportJobError>> StartReadSetExportJobAsResult(StartReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReadSetExportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReadSetExportJobRequest` | `src/AmazonHealthomics/Requests/Sequencestore/StartReadSetExportJobRequest.cs` |
| `SequencestoreExportjobRequest` | `src/AmazonHealthomics/Models/SequencestoreExportjobRequest.cs` |
| `StartReadSetExportJobResponse` | `src/AmazonHealthomics/Models/StartReadSetExportJobResponse.cs` |
| `StartReadSetExportJobError` | `src/AmazonHealthomics/Errors/StartReadSetExportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### StartReadSetImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartReadSetImportJob(StartReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`
- **Returns**: `StartReadSetImportJobResponse`
- **Result**: `Task<ApiResult<StartReadSetImportJobResponse, StartReadSetImportJobError>> StartReadSetImportJobAsResult(StartReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReadSetImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReadSetImportJobRequest` | `src/AmazonHealthomics/Requests/Sequencestore/StartReadSetImportJobRequest.cs` |
| `SequencestoreImportjobRequest` | `src/AmazonHealthomics/Models/SequencestoreImportjobRequest.cs` |
| `StartReadSetImportJobResponse` | `src/AmazonHealthomics/Models/StartReadSetImportJobResponse.cs` |
| `StartReadSetImportJobError` | `src/AmazonHealthomics/Errors/StartReadSetImportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UploadReadSetPart

- **Auth**: `options.Sigv4`
- **Signature**: `UploadReadSetPart(UploadReadSetPartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SequenceStoreId`, `UploadId`, `PartSource`, `PartNumber`
- **Query params (wire ← C#)**: `partSource` ← `PartSource`, `partNumber` ← `PartNumber`
- **Returns**: `UploadReadSetPartResponse`
- **Result**: `Task<ApiResult<UploadReadSetPartResponse, UploadReadSetPartError>> UploadReadSetPartAsResult(UploadReadSetPartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadReadSetPartError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadReadSetPartRequest` | `src/AmazonHealthomics/Requests/Sequencestore/UploadReadSetPartRequest.cs` |
| `UploadReadSetPartResponse` | `src/AmazonHealthomics/Models/UploadReadSetPartResponse.cs` |
| `UploadReadSetPartError` | `src/AmazonHealthomics/Errors/UploadReadSetPartError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

