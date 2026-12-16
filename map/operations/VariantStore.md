<!-- Generated file — do not edit; regenerated with the SDK. -->

# VariantStore — operations

Accessor: `client.VariantStore` · Source: `src/AmazonHealthomics/Api/VariantStore.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVariantStore

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVariantStore(CreateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateVariantStoreResponse`
- **Result**: `Task<ApiResult<CreateVariantStoreResponse, CreateVariantStoreError>> CreateVariantStoreAsResult(CreateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVariantStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVariantStoreRequest` | `src/AmazonHealthomics/Requests/VariantStore/CreateVariantStoreRequest.cs` |
| `VariantStoreRequest` | `src/AmazonHealthomics/Models/VariantStoreRequest.cs` |
| `CreateVariantStoreResponse` | `src/AmazonHealthomics/Models/CreateVariantStoreResponse.cs` |
| `CreateVariantStoreError` | `src/AmazonHealthomics/Errors/CreateVariantStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteVariantStore

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVariantStore(DeleteVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `DeleteVariantStoreResponse`
- **Result**: `Task<ApiResult<DeleteVariantStoreResponse, DeleteVariantStoreError>> DeleteVariantStoreAsResult(DeleteVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVariantStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVariantStoreRequest` | `src/AmazonHealthomics/Requests/VariantStore/DeleteVariantStoreRequest.cs` |
| `DeleteVariantStoreResponse` | `src/AmazonHealthomics/Models/DeleteVariantStoreResponse.cs` |
| `DeleteVariantStoreError` | `src/AmazonHealthomics/Errors/DeleteVariantStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetVariantStore

- **Auth**: `options.Sigv4`
- **Signature**: `GetVariantStore(GetVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetVariantStoreResponse`
- **Result**: `Task<ApiResult<GetVariantStoreResponse, GetVariantStoreError>> GetVariantStoreAsResult(GetVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetVariantStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVariantStoreRequest` | `src/AmazonHealthomics/Requests/VariantStore/GetVariantStoreRequest.cs` |
| `GetVariantStoreResponse` | `src/AmazonHealthomics/Models/GetVariantStoreResponse.cs` |
| `GetVariantStoreError` | `src/AmazonHealthomics/Errors/GetVariantStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UpdateVariantStore

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVariantStore(UpdateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateVariantStoreResponse`
- **Result**: `Task<ApiResult<UpdateVariantStoreResponse, UpdateVariantStoreError>> UpdateVariantStoreAsResult(UpdateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateVariantStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVariantStoreRequest` | `src/AmazonHealthomics/Requests/VariantStore/UpdateVariantStoreRequest.cs` |
| `VariantStoreRequestUpdateVariantStore` | `src/AmazonHealthomics/Models/VariantStoreRequestUpdateVariantStore.cs` |
| `UpdateVariantStoreResponse` | `src/AmazonHealthomics/Models/UpdateVariantStoreResponse.cs` |
| `UpdateVariantStoreError` | `src/AmazonHealthomics/Errors/UpdateVariantStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

