<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sequencestores — operations

Accessor: `client.Sequencestores` · Source: `src/AmazonHealthomics/Api/Sequencestores.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSequenceStore2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSequenceStore2(CreateSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSequenceStoreResponse`
- **Result**: `Task<ApiResult<CreateSequenceStoreResponse, CreateSequenceStore2Error>> CreateSequenceStore2AsResult(CreateSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSequenceStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSequenceStore2Request` | `src/AmazonHealthomics/Requests/Sequencestores/CreateSequenceStore2Request.cs` |
| `SequencestoreRequest` | `src/AmazonHealthomics/Models/SequencestoreRequest.cs` |
| `CreateSequenceStoreResponse` | `src/AmazonHealthomics/Models/CreateSequenceStoreResponse.cs` |
| `CreateSequenceStore2Error` | `src/AmazonHealthomics/Errors/CreateSequenceStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteSequenceStore2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSequenceStore2(DeleteSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSequenceStore2Error>> DeleteSequenceStore2AsResult(DeleteSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSequenceStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSequenceStore2Request` | `src/AmazonHealthomics/Requests/Sequencestores/DeleteSequenceStore2Request.cs` |
| `DeleteSequenceStore2Error` | `src/AmazonHealthomics/Errors/DeleteSequenceStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetSequenceStore2

- **Auth**: `options.Sigv4`
- **Signature**: `GetSequenceStore2(GetSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetSequenceStoreResponse`
- **Result**: `Task<ApiResult<GetSequenceStoreResponse, GetSequenceStore2Error>> GetSequenceStore2AsResult(GetSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSequenceStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSequenceStore2Request` | `src/AmazonHealthomics/Requests/Sequencestores/GetSequenceStore2Request.cs` |
| `GetSequenceStoreResponse` | `src/AmazonHealthomics/Models/GetSequenceStoreResponse.cs` |
| `GetSequenceStore2Error` | `src/AmazonHealthomics/Errors/GetSequenceStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListSequenceStores

- **Auth**: `options.Sigv4`
- **Signature**: `ListSequenceStores(ListSequenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSequenceStoresResponse`
- **Result**: `Task<ApiResult<ListSequenceStoresResponse, ListSequenceStoresError>> ListSequenceStoresAsResult(ListSequenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSequenceStoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSequenceStoresRequest` | `src/AmazonHealthomics/Requests/Sequencestores/ListSequenceStoresRequest.cs` |
| `SequencestoresRequest` | `src/AmazonHealthomics/Models/SequencestoresRequest.cs` |
| `ListSequenceStoresResponse` | `src/AmazonHealthomics/Models/ListSequenceStoresResponse.cs` |
| `ListSequenceStoresError` | `src/AmazonHealthomics/Errors/ListSequenceStoresError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UpdateSequenceStore

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSequenceStore(UpdateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UpdateSequenceStoreResponse`
- **Result**: `Task<ApiResult<UpdateSequenceStoreResponse, UpdateSequenceStoreError>> UpdateSequenceStoreAsResult(UpdateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSequenceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSequenceStoreRequest` | `src/AmazonHealthomics/Requests/Sequencestores/UpdateSequenceStoreRequest.cs` |
| `SequencestoreRequestUpdateSequenceStore` | `src/AmazonHealthomics/Models/SequencestoreRequestUpdateSequenceStore.cs` |
| `UpdateSequenceStoreResponse` | `src/AmazonHealthomics/Models/UpdateSequenceStoreResponse.cs` |
| `UpdateSequenceStoreError` | `src/AmazonHealthomics/Errors/UpdateSequenceStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

