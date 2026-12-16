<!-- Generated file — do not edit; regenerated with the SDK. -->

# Referencestore — operations

Accessor: `client.Referencestore` · Source: `src/AmazonHealthomics/Api/Referencestore.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReferenceStore

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReferenceStore(CreateReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateReferenceStoreResponse`
- **Result**: `Task<ApiResult<CreateReferenceStoreResponse, CreateReferenceStoreError>> CreateReferenceStoreAsResult(CreateReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReferenceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReferenceStoreRequest` | `src/AmazonHealthomics/Requests/Referencestore/CreateReferenceStoreRequest.cs` |
| `ReferencestoreRequest` | `src/AmazonHealthomics/Models/ReferencestoreRequest.cs` |
| `CreateReferenceStoreResponse` | `src/AmazonHealthomics/Models/CreateReferenceStoreResponse.cs` |
| `CreateReferenceStoreError` | `src/AmazonHealthomics/Errors/CreateReferenceStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteReference

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReference(DeleteReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ReferenceStoreId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteReferenceError>> DeleteReferenceAsResult(DeleteReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReferenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReferenceRequest` | `src/AmazonHealthomics/Requests/Referencestore/DeleteReferenceRequest.cs` |
| `DeleteReferenceError` | `src/AmazonHealthomics/Errors/DeleteReferenceError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteReferenceStore

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReferenceStore(DeleteReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteReferenceStoreError>> DeleteReferenceStoreAsResult(DeleteReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReferenceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReferenceStoreRequest` | `src/AmazonHealthomics/Requests/Referencestore/DeleteReferenceStoreRequest.cs` |
| `DeleteReferenceStoreError` | `src/AmazonHealthomics/Errors/DeleteReferenceStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReference

- **Auth**: `options.Sigv4`
- **Signature**: `GetReference(GetReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ReferenceStoreId`, `PartNumber`
- **Query params (wire ← C#)**: `partNumber` ← `PartNumber`, `file` ← `File`
- **Returns**: `GetReferenceResponse`
- **Result**: `Task<ApiResult<GetReferenceResponse, GetReferenceError>> GetReferenceAsResult(GetReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReferenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetRangeNotSatisfiableException([NotNullWhen(true)] out RangeNotSatisfiableException? value)` [416] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReferenceRequest` | `src/AmazonHealthomics/Requests/Referencestore/GetReferenceRequest.cs` |
| `GetReferenceResponse` | `src/AmazonHealthomics/Models/GetReferenceResponse.cs` |
| `GetReferenceError` | `src/AmazonHealthomics/Errors/GetReferenceError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `RangeNotSatisfiableException` | `src/AmazonHealthomics/Models/RangeNotSatisfiableException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReferenceImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetReferenceImportJob(GetReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ReferenceStoreId`
- **Returns**: `GetReferenceImportJobResponse`
- **Result**: `Task<ApiResult<GetReferenceImportJobResponse, GetReferenceImportJobError>> GetReferenceImportJobAsResult(GetReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReferenceImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReferenceImportJobRequest` | `src/AmazonHealthomics/Requests/Referencestore/GetReferenceImportJobRequest.cs` |
| `GetReferenceImportJobResponse` | `src/AmazonHealthomics/Models/GetReferenceImportJobResponse.cs` |
| `GetReferenceImportJobError` | `src/AmazonHealthomics/Errors/GetReferenceImportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReferenceMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetReferenceMetadata(GetReferenceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ReferenceStoreId`
- **Returns**: `GetReferenceMetadataResponse`
- **Result**: `Task<ApiResult<GetReferenceMetadataResponse, GetReferenceMetadataError>> GetReferenceMetadataAsResult(GetReferenceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReferenceMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReferenceMetadataRequest` | `src/AmazonHealthomics/Requests/Referencestore/GetReferenceMetadataRequest.cs` |
| `GetReferenceMetadataResponse` | `src/AmazonHealthomics/Models/GetReferenceMetadataResponse.cs` |
| `GetReferenceMetadataError` | `src/AmazonHealthomics/Errors/GetReferenceMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetReferenceStore

- **Auth**: `options.Sigv4`
- **Signature**: `GetReferenceStore(GetReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetReferenceStoreResponse`
- **Result**: `Task<ApiResult<GetReferenceStoreResponse, GetReferenceStoreError>> GetReferenceStoreAsResult(GetReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReferenceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReferenceStoreRequest` | `src/AmazonHealthomics/Requests/Referencestore/GetReferenceStoreRequest.cs` |
| `GetReferenceStoreResponse` | `src/AmazonHealthomics/Models/GetReferenceStoreResponse.cs` |
| `GetReferenceStoreError` | `src/AmazonHealthomics/Errors/GetReferenceStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReferenceImportJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListReferenceImportJobs(ListReferenceImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReferenceStoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReferenceImportJobsResponse`
- **Result**: `Task<ApiResult<ListReferenceImportJobsResponse, ListReferenceImportJobsError>> ListReferenceImportJobsAsResult(ListReferenceImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReferenceImportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReferenceImportJobsRequest` | `src/AmazonHealthomics/Requests/Referencestore/ListReferenceImportJobsRequest.cs` |
| `ReferencestoreImportjobsRequest` | `src/AmazonHealthomics/Models/ReferencestoreImportjobsRequest.cs` |
| `ListReferenceImportJobsResponse` | `src/AmazonHealthomics/Models/ListReferenceImportJobsResponse.cs` |
| `ListReferenceImportJobsError` | `src/AmazonHealthomics/Errors/ListReferenceImportJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReferenceStores

- **Auth**: `options.Sigv4`
- **Signature**: `ListReferenceStores(ListReferenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReferenceStoresResponse`
- **Result**: `Task<ApiResult<ListReferenceStoresResponse, ListReferenceStoresError>> ListReferenceStoresAsResult(ListReferenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReferenceStoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReferenceStoresRequest` | `src/AmazonHealthomics/Requests/Referencestore/ListReferenceStoresRequest.cs` |
| `ReferencestoresRequest` | `src/AmazonHealthomics/Models/ReferencestoresRequest.cs` |
| `ListReferenceStoresResponse` | `src/AmazonHealthomics/Models/ListReferenceStoresResponse.cs` |
| `ListReferenceStoresError` | `src/AmazonHealthomics/Errors/ListReferenceStoresError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListReferences

- **Auth**: `options.Sigv4`
- **Signature**: `ListReferences(ListReferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReferenceStoreId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReferencesResponse`
- **Result**: `Task<ApiResult<ListReferencesResponse, ListReferencesError>> ListReferencesAsResult(ListReferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReferencesRequest` | `src/AmazonHealthomics/Requests/Referencestore/ListReferencesRequest.cs` |
| `ReferencestoreReferencesRequest` | `src/AmazonHealthomics/Models/ReferencestoreReferencesRequest.cs` |
| `ListReferencesResponse` | `src/AmazonHealthomics/Models/ListReferencesResponse.cs` |
| `ListReferencesError` | `src/AmazonHealthomics/Errors/ListReferencesError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### StartReferenceImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartReferenceImportJob(StartReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReferenceStoreId`
- **Returns**: `StartReferenceImportJobResponse`
- **Result**: `Task<ApiResult<StartReferenceImportJobResponse, StartReferenceImportJobError>> StartReferenceImportJobAsResult(StartReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReferenceImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReferenceImportJobRequest` | `src/AmazonHealthomics/Requests/Referencestore/StartReferenceImportJobRequest.cs` |
| `ReferencestoreImportjobRequest` | `src/AmazonHealthomics/Models/ReferencestoreImportjobRequest.cs` |
| `StartReferenceImportJobResponse` | `src/AmazonHealthomics/Models/StartReferenceImportJobResponse.cs` |
| `StartReferenceImportJobError` | `src/AmazonHealthomics/Errors/StartReferenceImportJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

