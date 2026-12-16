<!-- Generated file — do not edit; regenerated with the SDK. -->

# S3Accesspolicy — operations

Accessor: `client.S3Accesspolicy` · Source: `src/AmazonHealthomics/Api/S3Accesspolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteS3AccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteS3AccessPolicy(DeleteS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `S3AccessPointArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteS3AccessPolicyError>> DeleteS3AccessPolicyAsResult(DeleteS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteS3AccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteS3AccessPolicyRequest` | `src/AmazonHealthomics/Requests/S3Accesspolicy/DeleteS3AccessPolicyRequest.cs` |
| `DeleteS3AccessPolicyError` | `src/AmazonHealthomics/Errors/DeleteS3AccessPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetS3AccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetS3AccessPolicy(GetS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `S3AccessPointArn`
- **Returns**: `GetS3AccessPolicyResponse`
- **Result**: `Task<ApiResult<GetS3AccessPolicyResponse, GetS3AccessPolicyError>> GetS3AccessPolicyAsResult(GetS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetS3AccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetS3AccessPolicyRequest` | `src/AmazonHealthomics/Requests/S3Accesspolicy/GetS3AccessPolicyRequest.cs` |
| `GetS3AccessPolicyResponse` | `src/AmazonHealthomics/Models/GetS3AccessPolicyResponse.cs` |
| `GetS3AccessPolicyError` | `src/AmazonHealthomics/Errors/GetS3AccessPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### PutS3AccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutS3AccessPolicy(PutS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `S3AccessPointArn`
- **Returns**: `PutS3AccessPolicyResponse`
- **Result**: `Task<ApiResult<PutS3AccessPolicyResponse, PutS3AccessPolicyError>> PutS3AccessPolicyAsResult(PutS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutS3AccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetNotSupportedOperationException([NotNullWhen(true)] out NotSupportedOperationException? value)` [405] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutS3AccessPolicyRequest` | `src/AmazonHealthomics/Requests/S3Accesspolicy/PutS3AccessPolicyRequest.cs` |
| `S3AccesspolicyRequest` | `src/AmazonHealthomics/Models/S3AccesspolicyRequest.cs` |
| `PutS3AccessPolicyResponse` | `src/AmazonHealthomics/Models/PutS3AccessPolicyResponse.cs` |
| `PutS3AccessPolicyError` | `src/AmazonHealthomics/Errors/PutS3AccessPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `NotSupportedOperationException` | `src/AmazonHealthomics/Models/NotSupportedOperationException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

