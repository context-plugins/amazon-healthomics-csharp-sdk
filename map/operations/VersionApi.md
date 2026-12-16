<!-- Generated file — do not edit; regenerated with the SDK. -->

# VersionApi — operations

Accessor: `client.VersionApi` · Source: `src/AmazonHealthomics/Api/VersionApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAnnotationStoreVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAnnotationStoreVersion(CreateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `CreateAnnotationStoreVersionResponse`
- **Result**: `Task<ApiResult<CreateAnnotationStoreVersionResponse, CreateAnnotationStoreVersionError>> CreateAnnotationStoreVersionAsResult(CreateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAnnotationStoreVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnnotationStoreVersionRequest` | `src/AmazonHealthomics/Requests/VersionApi/CreateAnnotationStoreVersionRequest.cs` |
| `AnnotationStoreVersionRequest` | `src/AmazonHealthomics/Models/AnnotationStoreVersionRequest.cs` |
| `CreateAnnotationStoreVersionResponse` | `src/AmazonHealthomics/Models/CreateAnnotationStoreVersionResponse.cs` |
| `CreateAnnotationStoreVersionError` | `src/AmazonHealthomics/Errors/CreateAnnotationStoreVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### CreateWorkflowVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateWorkflowVersion(CreateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`
- **Returns**: `CreateWorkflowVersionResponse`
- **Result**: `Task<ApiResult<CreateWorkflowVersionResponse, CreateWorkflowVersionError>> CreateWorkflowVersionAsResult(CreateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWorkflowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkflowVersionRequest` | `src/AmazonHealthomics/Requests/VersionApi/CreateWorkflowVersionRequest.cs` |
| `WorkflowVersionRequest` | `src/AmazonHealthomics/Models/WorkflowVersionRequest.cs` |
| `CreateWorkflowVersionResponse` | `src/AmazonHealthomics/Models/CreateWorkflowVersionResponse.cs` |
| `CreateWorkflowVersionError` | `src/AmazonHealthomics/Errors/CreateWorkflowVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteAnnotationStoreVersions2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnnotationStoreVersions2(DeleteAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `DeleteAnnotationStoreVersionsResponse`
- **Result**: `Task<ApiResult<DeleteAnnotationStoreVersionsResponse, DeleteAnnotationStoreVersions2Error>> DeleteAnnotationStoreVersions2AsResult(DeleteAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAnnotationStoreVersions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnnotationStoreVersions2Request` | `src/AmazonHealthomics/Requests/VersionApi/DeleteAnnotationStoreVersions2Request.cs` |
| `AnnotationStoreVersionsDeleteRequest` | `src/AmazonHealthomics/Models/AnnotationStoreVersionsDeleteRequest.cs` |
| `DeleteAnnotationStoreVersionsResponse` | `src/AmazonHealthomics/Models/DeleteAnnotationStoreVersionsResponse.cs` |
| `DeleteAnnotationStoreVersions2Error` | `src/AmazonHealthomics/Errors/DeleteAnnotationStoreVersions2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### DeleteWorkflowVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkflowVersion(DeleteWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`, `VersionName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteWorkflowVersionError>> DeleteWorkflowVersionAsResult(DeleteWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWorkflowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkflowVersionRequest` | `src/AmazonHealthomics/Requests/VersionApi/DeleteWorkflowVersionRequest.cs` |
| `DeleteWorkflowVersionError` | `src/AmazonHealthomics/Errors/DeleteWorkflowVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetAnnotationStoreVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetAnnotationStoreVersion(GetAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `VersionName`
- **Returns**: `GetAnnotationStoreVersionResponse`
- **Result**: `Task<ApiResult<GetAnnotationStoreVersionResponse, GetAnnotationStoreVersionError>> GetAnnotationStoreVersionAsResult(GetAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAnnotationStoreVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnnotationStoreVersionRequest` | `src/AmazonHealthomics/Requests/VersionApi/GetAnnotationStoreVersionRequest.cs` |
| `GetAnnotationStoreVersionResponse` | `src/AmazonHealthomics/Models/GetAnnotationStoreVersionResponse.cs` |
| `GetAnnotationStoreVersionError` | `src/AmazonHealthomics/Errors/GetAnnotationStoreVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### GetWorkflowVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkflowVersion(GetWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`, `VersionName`
- **Query params (wire ← C#)**: `type` ← `Type`, `export` ← `Export`, `workflowOwnerId` ← `WorkflowOwnerId`
- **Returns**: `GetWorkflowVersionResponse`
- **Result**: `Task<ApiResult<GetWorkflowVersionResponse, GetWorkflowVersionError>> GetWorkflowVersionAsResult(GetWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkflowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkflowVersionRequest` | `src/AmazonHealthomics/Requests/VersionApi/GetWorkflowVersionRequest.cs` |
| `GetWorkflowVersionResponse` | `src/AmazonHealthomics/Models/GetWorkflowVersionResponse.cs` |
| `GetWorkflowVersionError` | `src/AmazonHealthomics/Errors/GetWorkflowVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListAnnotationStoreVersions2

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnnotationStoreVersions2(ListAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAnnotationStoreVersionsResponse`
- **Result**: `Task<ApiResult<ListAnnotationStoreVersionsResponse, ListAnnotationStoreVersions2Error>> ListAnnotationStoreVersions2AsResult(ListAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnnotationStoreVersions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnnotationStoreVersions2Request` | `src/AmazonHealthomics/Requests/VersionApi/ListAnnotationStoreVersions2Request.cs` |
| `AnnotationStoreVersionsRequest` | `src/AmazonHealthomics/Models/AnnotationStoreVersionsRequest.cs` |
| `ListAnnotationStoreVersionsResponse` | `src/AmazonHealthomics/Models/ListAnnotationStoreVersionsResponse.cs` |
| `ListAnnotationStoreVersions2Error` | `src/AmazonHealthomics/Errors/ListAnnotationStoreVersions2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### ListWorkflowVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkflowVersions(ListWorkflowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`
- **Query params (wire ← C#)**: `type` ← `Type`, `workflowOwnerId` ← `WorkflowOwnerId`, `startingToken` ← `StartingToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListWorkflowVersionsResponse`
- **Result**: `Task<ApiResult<ListWorkflowVersionsResponse, ListWorkflowVersionsError>> ListWorkflowVersionsAsResult(ListWorkflowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkflowVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkflowVersionsRequest` | `src/AmazonHealthomics/Requests/VersionApi/ListWorkflowVersionsRequest.cs` |
| `ListWorkflowVersionsResponse` | `src/AmazonHealthomics/Models/ListWorkflowVersionsResponse.cs` |
| `ListWorkflowVersionsError` | `src/AmazonHealthomics/Errors/ListWorkflowVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UpdateAnnotationStoreVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAnnotationStoreVersion(UpdateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `VersionName`
- **Returns**: `UpdateAnnotationStoreVersionResponse`
- **Result**: `Task<ApiResult<UpdateAnnotationStoreVersionResponse, UpdateAnnotationStoreVersionError>> UpdateAnnotationStoreVersionAsResult(UpdateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAnnotationStoreVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnnotationStoreVersionRequest` | `src/AmazonHealthomics/Requests/VersionApi/UpdateAnnotationStoreVersionRequest.cs` |
| `AnnotationStoreVersionRequestUpdateAnnotationStoreVersion` | `src/AmazonHealthomics/Models/AnnotationStoreVersionRequestUpdateAnnotationStoreVersion.cs` |
| `UpdateAnnotationStoreVersionResponse` | `src/AmazonHealthomics/Models/UpdateAnnotationStoreVersionResponse.cs` |
| `UpdateAnnotationStoreVersionError` | `src/AmazonHealthomics/Errors/UpdateAnnotationStoreVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

### UpdateWorkflowVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkflowVersion(UpdateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`, `VersionName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateWorkflowVersionError>> UpdateWorkflowVersionAsResult(UpdateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkflowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRequestTimeoutException([NotNullWhen(true)] out RequestTimeoutException? value)` [408] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkflowVersionRequest` | `src/AmazonHealthomics/Requests/VersionApi/UpdateWorkflowVersionRequest.cs` |
| `WorkflowVersionRequestUpdateWorkflowVersion` | `src/AmazonHealthomics/Models/WorkflowVersionRequestUpdateWorkflowVersion.cs` |
| `UpdateWorkflowVersionError` | `src/AmazonHealthomics/Errors/UpdateWorkflowVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonHealthomics/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonHealthomics/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonHealthomics/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonHealthomics/Models/ResourceNotFoundException.cs` |
| `RequestTimeoutException` | `src/AmazonHealthomics/Models/RequestTimeoutException.cs` |
| `ConflictException` | `src/AmazonHealthomics/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonHealthomics/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonHealthomics/Models/InternalServerException.cs` |

