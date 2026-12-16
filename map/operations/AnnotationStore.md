<!-- Generated file — do not edit; regenerated with the SDK. -->

# AnnotationStore — operations

Accessor: `client.AnnotationStore` · Source: `src/AmazonHealthomics/Api/AnnotationStore.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAnnotationStore

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAnnotationStore(CreateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAnnotationStoreResponse`
- **Result**: `Task<ApiResult<CreateAnnotationStoreResponse, CreateAnnotationStoreError>> CreateAnnotationStoreAsResult(CreateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAnnotationStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnnotationStoreRequest` | `src/AmazonHealthomics/Requests/AnnotationStore/CreateAnnotationStoreRequest.cs` |
| `AnnotationStoreRequest` | `src/AmazonHealthomics/Models/AnnotationStoreRequest.cs` |
| `CreateAnnotationStoreResponse` | `src/AmazonHealthomics/Models/CreateAnnotationStoreResponse.cs` |
| `CreateAnnotationStoreError` | `src/AmazonHealthomics/Errors/CreateAnnotationStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteAnnotationStore

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnnotationStore(DeleteAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `DeleteAnnotationStoreResponse`
- **Result**: `Task<ApiResult<DeleteAnnotationStoreResponse, DeleteAnnotationStoreError>> DeleteAnnotationStoreAsResult(DeleteAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAnnotationStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnnotationStoreRequest` | `src/AmazonHealthomics/Requests/AnnotationStore/DeleteAnnotationStoreRequest.cs` |
| `DeleteAnnotationStoreResponse` | `src/AmazonHealthomics/Models/DeleteAnnotationStoreResponse.cs` |
| `DeleteAnnotationStoreError` | `src/AmazonHealthomics/Errors/DeleteAnnotationStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetAnnotationStore

- **Auth**: `options.Sigv4`
- **Signature**: `GetAnnotationStore(GetAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetAnnotationStoreResponse`
- **Result**: `Task<ApiResult<GetAnnotationStoreResponse, GetAnnotationStoreError>> GetAnnotationStoreAsResult(GetAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAnnotationStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnnotationStoreRequest` | `src/AmazonHealthomics/Requests/AnnotationStore/GetAnnotationStoreRequest.cs` |
| `GetAnnotationStoreResponse` | `src/AmazonHealthomics/Models/GetAnnotationStoreResponse.cs` |
| `GetAnnotationStoreError` | `src/AmazonHealthomics/Errors/GetAnnotationStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UpdateAnnotationStore

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAnnotationStore(UpdateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateAnnotationStoreResponse`
- **Result**: `Task<ApiResult<UpdateAnnotationStoreResponse, UpdateAnnotationStoreError>> UpdateAnnotationStoreAsResult(UpdateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAnnotationStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnnotationStoreRequest` | `src/AmazonHealthomics/Requests/AnnotationStore/UpdateAnnotationStoreRequest.cs` |
| `AnnotationStoreRequestUpdateAnnotationStore` | `src/AmazonHealthomics/Models/AnnotationStoreRequestUpdateAnnotationStore.cs` |
| `UpdateAnnotationStoreResponse` | `src/AmazonHealthomics/Models/UpdateAnnotationStoreResponse.cs` |
| `UpdateAnnotationStoreError` | `src/AmazonHealthomics/Errors/UpdateAnnotationStoreError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

