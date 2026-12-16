<!-- Generated file — do not edit; regenerated with the SDK. -->

# VariantStores — operations

Accessor: `client.VariantStores` · Source: `src/AmazonHealthomics/Api/VariantStores.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVariantStore2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVariantStore2(CreateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateVariantStoreResponse`
- **Result**: `Task<ApiResult<CreateVariantStoreResponse, CreateVariantStore2Error>> CreateVariantStore2AsResult(CreateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVariantStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVariantStore2Request` | `src/AmazonHealthomics/Requests/VariantStores/CreateVariantStore2Request.cs` |
| `VariantStoreRequest` | `src/AmazonHealthomics/Models/VariantStoreRequest.cs` |
| `CreateVariantStoreResponse` | `src/AmazonHealthomics/Models/CreateVariantStoreResponse.cs` |
| `CreateVariantStore2Error` | `src/AmazonHealthomics/Errors/CreateVariantStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteVariantStore2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVariantStore2(DeleteVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `DeleteVariantStoreResponse`
- **Result**: `Task<ApiResult<DeleteVariantStoreResponse, DeleteVariantStore2Error>> DeleteVariantStore2AsResult(DeleteVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVariantStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVariantStore2Request` | `src/AmazonHealthomics/Requests/VariantStores/DeleteVariantStore2Request.cs` |
| `DeleteVariantStoreResponse` | `src/AmazonHealthomics/Models/DeleteVariantStoreResponse.cs` |
| `DeleteVariantStore2Error` | `src/AmazonHealthomics/Errors/DeleteVariantStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetVariantStore2

- **Auth**: `options.Sigv4`
- **Signature**: `GetVariantStore2(GetVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetVariantStoreResponse`
- **Result**: `Task<ApiResult<GetVariantStoreResponse, GetVariantStore2Error>> GetVariantStore2AsResult(GetVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetVariantStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVariantStore2Request` | `src/AmazonHealthomics/Requests/VariantStores/GetVariantStore2Request.cs` |
| `GetVariantStoreResponse` | `src/AmazonHealthomics/Models/GetVariantStoreResponse.cs` |
| `GetVariantStore2Error` | `src/AmazonHealthomics/Errors/GetVariantStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListVariantStores

- **Auth**: `options.Sigv4`
- **Signature**: `ListVariantStores(ListVariantStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListVariantStoresResponse`
- **Result**: `Task<ApiResult<ListVariantStoresResponse, ListVariantStoresError>> ListVariantStoresAsResult(ListVariantStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVariantStoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVariantStoresRequest` | `src/AmazonHealthomics/Requests/VariantStores/ListVariantStoresRequest.cs` |
| `VariantStoresRequest` | `src/AmazonHealthomics/Models/VariantStoresRequest.cs` |
| `ListVariantStoresResponse` | `src/AmazonHealthomics/Models/ListVariantStoresResponse.cs` |
| `ListVariantStoresError` | `src/AmazonHealthomics/Errors/ListVariantStoresError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UpdateVariantStore2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVariantStore2(UpdateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateVariantStoreResponse`
- **Result**: `Task<ApiResult<UpdateVariantStoreResponse, UpdateVariantStore2Error>> UpdateVariantStore2AsResult(UpdateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateVariantStore2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVariantStore2Request` | `src/AmazonHealthomics/Requests/VariantStores/UpdateVariantStore2Request.cs` |
| `VariantStoreRequestUpdateVariantStore` | `src/AmazonHealthomics/Models/VariantStoreRequestUpdateVariantStore.cs` |
| `UpdateVariantStoreResponse` | `src/AmazonHealthomics/Models/UpdateVariantStoreResponse.cs` |
| `UpdateVariantStore2Error` | `src/AmazonHealthomics/Errors/UpdateVariantStore2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

