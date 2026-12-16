using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonHealthomics.Core;
using AmazonHealthomics.Core.Exceptions;
using AmazonHealthomics.Core.Models;
using AmazonHealthomics.Core.Request;
using AmazonHealthomics.Core.Response;
using AmazonHealthomics.Errors;
using AmazonHealthomics.Models;
using AmazonHealthomics.Requests.VersionApi;

namespace AmazonHealthomics.Api;

public sealed class VersionApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VersionApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Annotation Store Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAnnotationStoreVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAnnotationStoreVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of an annotation store.
    /// </remarks>
    public Task<CreateAnnotationStoreVersionResponse> CreateAnnotationStoreVersion(CreateAnnotationStoreVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/annotationStore/{name}/version"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAnnotationStoreVersionResponse>(),
            CreateAnnotationStoreVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Annotation Store Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAnnotationStoreVersionResponse"/> of <see cref="CreateAnnotationStoreVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new version of an annotation store.
    /// </remarks>
    public Task<ApiResult<CreateAnnotationStoreVersionResponse, CreateAnnotationStoreVersionError>> CreateAnnotationStoreVersionAsResult(CreateAnnotationStoreVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/annotationStore/{name}/version"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAnnotationStoreVersionResponse>(),
            CreateAnnotationStoreVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateWorkflowVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWorkflowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new workflow version for the workflow that you specify with the workflowId parameter. When you create a new version of a workflow, you need to specify the configuration for the new version. It doesn't inherit any configuration values from the workflow. Provide a version name that is unique for this workflow. You cannot change the name after HealthOmics creates the version. Don't include any personally identifiable information (PII) in the version name. Version names appear in the workflow version ARN. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<CreateWorkflowVersionResponse> CreateWorkflowVersion(CreateWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workflow/{workflowId}/version"),
            [new TemplateParam("workflowId", request.WorkflowId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWorkflowVersionResponse>(),
            CreateWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateWorkflowVersionResponse"/> of <see cref="CreateWorkflowVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new workflow version for the workflow that you specify with the workflowId parameter. When you create a new version of a workflow, you need to specify the configuration for the new version. It doesn't inherit any configuration values from the workflow. Provide a version name that is unique for this workflow. You cannot change the name after HealthOmics creates the version. Don't include any personally identifiable information (PII) in the version name. Version names appear in the workflow version ARN. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<CreateWorkflowVersionResponse, CreateWorkflowVersionError>> CreateWorkflowVersionAsResult(CreateWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workflow/{workflowId}/version"),
            [new TemplateParam("workflowId", request.WorkflowId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWorkflowVersionResponse>(),
            CreateWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Annotation Store Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAnnotationStoreVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAnnotationStoreVersions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes one or multiple versions of an annotation store.
    /// </remarks>
    public Task<DeleteAnnotationStoreVersionsResponse> DeleteAnnotationStoreVersions2(DeleteAnnotationStoreVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/annotationStore/{name}/versions/delete"),
            [new TemplateParam("name", request.Name)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteAnnotationStoreVersionsResponse>(),
            DeleteAnnotationStoreVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Annotation Store Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAnnotationStoreVersionsResponse"/> of <see cref="DeleteAnnotationStoreVersions2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes one or multiple versions of an annotation store.
    /// </remarks>
    public Task<ApiResult<DeleteAnnotationStoreVersionsResponse, DeleteAnnotationStoreVersions2Error>> DeleteAnnotationStoreVersions2AsResult(DeleteAnnotationStoreVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/annotationStore/{name}/versions/delete"),
            [new TemplateParam("name", request.Name)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteAnnotationStoreVersionsResponse>(),
            DeleteAnnotationStoreVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWorkflowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a workflow version. Deleting a workflow version doesn't affect any ongoing runs that are using the workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<string> DeleteWorkflowVersion(DeleteWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workflow/{workflowId}/version/{versionName}"),
            [
                new TemplateParam("workflowId", request.WorkflowId),
                new TemplateParam("versionName", request.VersionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteWorkflowVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a workflow version. Deleting a workflow version doesn't affect any ongoing runs that are using the workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<string, DeleteWorkflowVersionError>> DeleteWorkflowVersionAsResult(DeleteWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workflow/{workflowId}/version/{versionName}"),
            [
                new TemplateParam("workflowId", request.WorkflowId),
                new TemplateParam("versionName", request.VersionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Annotation Store Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAnnotationStoreVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAnnotationStoreVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the metadata for an annotation store version.
    /// </remarks>
    public Task<GetAnnotationStoreVersionResponse> GetAnnotationStoreVersion(GetAnnotationStoreVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/annotationStore/{name}/version/{versionName}"),
            [new TemplateParam("name", request.Name), new TemplateParam("versionName", request.VersionName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAnnotationStoreVersionResponse>(),
            GetAnnotationStoreVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Annotation Store Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAnnotationStoreVersionResponse"/> of <see cref="GetAnnotationStoreVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the metadata for an annotation store version.
    /// </remarks>
    public Task<ApiResult<GetAnnotationStoreVersionResponse, GetAnnotationStoreVersionError>> GetAnnotationStoreVersionAsResult(GetAnnotationStoreVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/annotationStore/{name}/version/{versionName}"),
            [new TemplateParam("name", request.Name), new TemplateParam("versionName", request.VersionName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAnnotationStoreVersionResponse>(),
            GetAnnotationStoreVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkflowVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkflowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<GetWorkflowVersionResponse> GetWorkflowVersion(GetWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workflow/{workflowId}/version/{versionName}"),
            [
                new TemplateParam("workflowId", request.WorkflowId),
                new TemplateParam("versionName", request.VersionName),
            ],
            [
                new Param("type", request.Type),
                new Param("export", request.Export),
                new Param("workflowOwnerId", request.WorkflowOwnerId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkflowVersionResponse>(),
            GetWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWorkflowVersionResponse"/> of <see cref="GetWorkflowVersionError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<GetWorkflowVersionResponse, GetWorkflowVersionError>> GetWorkflowVersionAsResult(GetWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workflow/{workflowId}/version/{versionName}"),
            [
                new TemplateParam("workflowId", request.WorkflowId),
                new TemplateParam("versionName", request.VersionName),
            ],
            [
                new Param("type", request.Type),
                new Param("export", request.Export),
                new Param("workflowOwnerId", request.WorkflowOwnerId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkflowVersionResponse>(),
            GetWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Annotation Store Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnnotationStoreVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnnotationStoreVersions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of an annotation store.
    /// </remarks>
    public Task<ListAnnotationStoreVersionsResponse> ListAnnotationStoreVersions2(ListAnnotationStoreVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/annotationStore/{name}/versions"),
            [new TemplateParam("name", request.Name)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAnnotationStoreVersionsResponse>(),
            ListAnnotationStoreVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Annotation Store Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAnnotationStoreVersionsResponse"/> of <see cref="ListAnnotationStoreVersions2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of an annotation store.
    /// </remarks>
    public Task<ApiResult<ListAnnotationStoreVersionsResponse, ListAnnotationStoreVersions2Error>> ListAnnotationStoreVersions2AsResult(ListAnnotationStoreVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/annotationStore/{name}/versions"),
            [new TemplateParam("name", request.Name)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAnnotationStoreVersionsResponse>(),
            ListAnnotationStoreVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workflow Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWorkflowVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkflowVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the workflow versions for the specified workflow. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ListWorkflowVersionsResponse> ListWorkflowVersions(ListWorkflowVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workflow/{workflowId}/version"),
            [new TemplateParam("workflowId", request.WorkflowId)],
            [
                new Param("type", request.Type),
                new Param("workflowOwnerId", request.WorkflowOwnerId),
                new Param("startingToken", request.StartingToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkflowVersionsResponse>(),
            ListWorkflowVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workflow Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWorkflowVersionsResponse"/> of <see cref="ListWorkflowVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the workflow versions for the specified workflow. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<ListWorkflowVersionsResponse, ListWorkflowVersionsError>> ListWorkflowVersionsAsResult(ListWorkflowVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workflow/{workflowId}/version"),
            [new TemplateParam("workflowId", request.WorkflowId)],
            [
                new Param("type", request.Type),
                new Param("workflowOwnerId", request.WorkflowOwnerId),
                new Param("startingToken", request.StartingToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkflowVersionsResponse>(),
            ListWorkflowVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Annotation Store Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAnnotationStoreVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAnnotationStoreVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the description of an annotation store version.
    /// </remarks>
    public Task<UpdateAnnotationStoreVersionResponse> UpdateAnnotationStoreVersion(UpdateAnnotationStoreVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/annotationStore/{name}/version/{versionName}"),
            [new TemplateParam("name", request.Name), new TemplateParam("versionName", request.VersionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAnnotationStoreVersionResponse>(),
            UpdateAnnotationStoreVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Annotation Store Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAnnotationStoreVersionResponse"/> of <see cref="UpdateAnnotationStoreVersionError"/> instance.</returns>
    /// <remarks>
    /// Updates the description of an annotation store version.
    /// </remarks>
    public Task<ApiResult<UpdateAnnotationStoreVersionResponse, UpdateAnnotationStoreVersionError>> UpdateAnnotationStoreVersionAsResult(UpdateAnnotationStoreVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/annotationStore/{name}/version/{versionName}"),
            [new TemplateParam("name", request.Name), new TemplateParam("versionName", request.VersionName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAnnotationStoreVersionResponse>(),
            UpdateAnnotationStoreVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkflowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates information about the workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<string> UpdateWorkflowVersion(UpdateWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workflow/{workflowId}/version/{versionName}"),
            [
                new TemplateParam("workflowId", request.WorkflowId),
                new TemplateParam("versionName", request.VersionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workflow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateWorkflowVersionError"/> instance.</returns>
    /// <remarks>
    /// Updates information about the workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<string, UpdateWorkflowVersionError>> UpdateWorkflowVersionAsResult(UpdateWorkflowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workflow/{workflowId}/version/{versionName}"),
            [
                new TemplateParam("workflowId", request.WorkflowId),
                new TemplateParam("versionName", request.VersionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateWorkflowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
