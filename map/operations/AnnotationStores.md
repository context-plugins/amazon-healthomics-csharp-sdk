<!-- Generated file — do not edit; regenerated with the SDK. -->

# AnnotationStores — operations

Accessor: `client.AnnotationStores` · Source: `src/AmazonHealthomics/Api/AnnotationStores.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAnnotationStore2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAnnotationStore2(CreateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAnnotationStoreResponse`
- **Result**: `Task<ApiResult<CreateAnnotationStoreResponse, CreateAnnotationStore2Error>> CreateAnnotationStore2AsResult(CreateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAnnotationStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnnotationStore2Request` | `src/AmazonHealthomics/Requests/AnnotationStores/CreateAnnotationStore2Request.cs` |
| `AnnotationStoreRequest` | `src/AmazonHealthomics/Models/AnnotationStoreRequest.cs` |
| `CreateAnnotationStoreResponse` | `src/AmazonHealthomics/Models/CreateAnnotationStoreResponse.cs` |
| `CreateAnnotationStore2Error` | `src/AmazonHealthomics/Errors/CreateAnnotationStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteAnnotationStore2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnnotationStore2(DeleteAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `DeleteAnnotationStoreResponse`
- **Result**: `Task<ApiResult<DeleteAnnotationStoreResponse, DeleteAnnotationStore2Error>> DeleteAnnotationStore2AsResult(DeleteAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAnnotationStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnnotationStore2Request` | `src/AmazonHealthomics/Requests/AnnotationStores/DeleteAnnotationStore2Request.cs` |
| `DeleteAnnotationStoreResponse` | `src/AmazonHealthomics/Models/DeleteAnnotationStoreResponse.cs` |
| `DeleteAnnotationStore2Error` | `src/AmazonHealthomics/Errors/DeleteAnnotationStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetAnnotationStore2

- **Auth**: `options.Sigv4`
- **Signature**: `GetAnnotationStore2(GetAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetAnnotationStoreResponse`
- **Result**: `Task<ApiResult<GetAnnotationStoreResponse, GetAnnotationStore2Error>> GetAnnotationStore2AsResult(GetAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAnnotationStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnnotationStore2Request` | `src/AmazonHealthomics/Requests/AnnotationStores/GetAnnotationStore2Request.cs` |
| `GetAnnotationStoreResponse` | `src/AmazonHealthomics/Models/GetAnnotationStoreResponse.cs` |
| `GetAnnotationStore2Error` | `src/AmazonHealthomics/Errors/GetAnnotationStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListAnnotationStores

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnnotationStores(ListAnnotationStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAnnotationStoresResponse`
- **Result**: `Task<ApiResult<ListAnnotationStoresResponse, ListAnnotationStoresError>> ListAnnotationStoresAsResult(ListAnnotationStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnnotationStoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnnotationStoresRequest` | `src/AmazonHealthomics/Requests/AnnotationStores/ListAnnotationStoresRequest.cs` |
| `AnnotationStoresRequest` | `src/AmazonHealthomics/Models/AnnotationStoresRequest.cs` |
| `ListAnnotationStoresResponse` | `src/AmazonHealthomics/Models/ListAnnotationStoresResponse.cs` |
| `ListAnnotationStoresError` | `src/AmazonHealthomics/Errors/ListAnnotationStoresError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UpdateAnnotationStore2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAnnotationStore2(UpdateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateAnnotationStoreResponse`
- **Result**: `Task<ApiResult<UpdateAnnotationStoreResponse, UpdateAnnotationStore2Error>> UpdateAnnotationStore2AsResult(UpdateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAnnotationStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnnotationStore2Request` | `src/AmazonHealthomics/Requests/AnnotationStores/UpdateAnnotationStore2Request.cs` |
| `AnnotationStoreRequestUpdateAnnotationStore` | `src/AmazonHealthomics/Models/AnnotationStoreRequestUpdateAnnotationStore.cs` |
| `UpdateAnnotationStoreResponse` | `src/AmazonHealthomics/Models/UpdateAnnotationStoreResponse.cs` |
| `UpdateAnnotationStore2Error` | `src/AmazonHealthomics/Errors/UpdateAnnotationStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

