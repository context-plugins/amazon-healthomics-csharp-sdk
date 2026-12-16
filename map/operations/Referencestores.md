<!-- Generated file — do not edit; regenerated with the SDK. -->

# Referencestores — operations

Accessor: `client.Referencestores` · Source: `src/AmazonHealthomics/Api/Referencestores.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListReferenceStores2

- **Auth**: `options.Sigv4`
- **Signature**: `ListReferenceStores2(ListReferenceStores2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReferenceStoresResponse`
- **Result**: `Task<ApiResult<ListReferenceStoresResponse, ListReferenceStores2Error>> ListReferenceStores2AsResult(ListReferenceStores2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReferenceStores2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReferenceStores2Request` | `src/AmazonHealthomics/Requests/Referencestores/ListReferenceStores2Request.cs` |
| `ReferencestoresRequest` | `src/AmazonHealthomics/Models/ReferencestoresRequest.cs` |
| `ListReferenceStoresResponse` | `src/AmazonHealthomics/Models/ListReferenceStoresResponse.cs` |
| `ListReferenceStores2Error` | `src/AmazonHealthomics/Errors/ListReferenceStores2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

