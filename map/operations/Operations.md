<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonHealthomics/Api/Operations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAnnotationStoreVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnnotationStoreVersions(DeleteAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `DeleteAnnotationStoreVersionsResponse`
- **Result**: `Task<ApiResult<DeleteAnnotationStoreVersionsResponse, DeleteAnnotationStoreVersionsError>> DeleteAnnotationStoreVersionsAsResult(DeleteAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAnnotationStoreVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnnotationStoreVersionsRequest` | `src/AmazonHealthomics/Requests/Operations/DeleteAnnotationStoreVersionsRequest.cs` |
| `AnnotationStoreVersionsDeleteRequest` | `src/AmazonHealthomics/Models/AnnotationStoreVersionsDeleteRequest.cs` |
| `DeleteAnnotationStoreVersionsResponse` | `src/AmazonHealthomics/Models/DeleteAnnotationStoreVersionsResponse.cs` |
| `DeleteAnnotationStoreVersionsError` | `src/AmazonHealthomics/Errors/DeleteAnnotationStoreVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListAnnotationStoreVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnnotationStoreVersions(ListAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAnnotationStoreVersionsResponse`
- **Result**: `Task<ApiResult<ListAnnotationStoreVersionsResponse, ListAnnotationStoreVersionsError>> ListAnnotationStoreVersionsAsResult(ListAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnnotationStoreVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnnotationStoreVersionsRequest` | `src/AmazonHealthomics/Requests/Operations/ListAnnotationStoreVersionsRequest.cs` |
| `AnnotationStoreVersionsRequest` | `src/AmazonHealthomics/Models/AnnotationStoreVersionsRequest.cs` |
| `ListAnnotationStoreVersionsResponse` | `src/AmazonHealthomics/Models/ListAnnotationStoreVersionsResponse.cs` |
| `ListAnnotationStoreVersionsError` | `src/AmazonHealthomics/Errors/ListAnnotationStoreVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListShares

- **Auth**: `options.Sigv4`
- **Signature**: `ListShares(ListSharesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSharesResponse`
- **Result**: `Task<ApiResult<ListSharesResponse, ListSharesError>> ListSharesAsResult(ListSharesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSharesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSharesRequest` | `src/AmazonHealthomics/Requests/Operations/ListSharesRequest.cs` |
| `SharesRequest` | `src/AmazonHealthomics/Models/SharesRequest.cs` |
| `ListSharesResponse` | `src/AmazonHealthomics/Models/ListSharesResponse.cs` |
| `ListSharesError` | `src/AmazonHealthomics/Errors/ListSharesError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

