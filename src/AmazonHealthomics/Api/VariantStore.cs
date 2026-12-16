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
using AmazonHealthomics.Requests.VariantStore;

namespace AmazonHealthomics.Api;

public sealed class VariantStore
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VariantStore(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateVariantStoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVariantStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Creates a variant store.
    /// </remarks>
    public Task<CreateVariantStoreResponse> CreateVariantStore(CreateVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/variantStore"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVariantStoreResponse>(),
            CreateVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateVariantStoreResponse"/> of <see cref="CreateVariantStoreError"/> instance.</returns>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Creates a variant store.
    /// </remarks>
    public Task<ApiResult<CreateVariantStoreResponse, CreateVariantStoreError>> CreateVariantStoreAsResult(CreateVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/variantStore"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVariantStoreResponse>(),
            CreateVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteVariantStoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteVariantStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Deletes a variant store.
    /// </remarks>
    public Task<DeleteVariantStoreResponse> DeleteVariantStore(DeleteVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/variantStore/{name}"),
            [new TemplateParam("name", request.Name)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVariantStoreResponse>(),
            DeleteVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteVariantStoreResponse"/> of <see cref="DeleteVariantStoreError"/> instance.</returns>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Deletes a variant store.
    /// </remarks>
    public Task<ApiResult<DeleteVariantStoreResponse, DeleteVariantStoreError>> DeleteVariantStoreAsResult(DeleteVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/variantStore/{name}"),
            [new TemplateParam("name", request.Name)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVariantStoreResponse>(),
            DeleteVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetVariantStoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVariantStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about a variant store.
    /// </remarks>
    public Task<GetVariantStoreResponse> GetVariantStore(GetVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/variantStore/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetVariantStoreResponse>(),
            GetVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetVariantStoreResponse"/> of <see cref="GetVariantStoreError"/> instance.</returns>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about a variant store.
    /// </remarks>
    public Task<ApiResult<GetVariantStoreResponse, GetVariantStoreError>> GetVariantStoreAsResult(GetVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/variantStore/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetVariantStoreResponse>(),
            GetVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateVariantStoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateVariantStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Updates a variant store.
    /// </remarks>
    public Task<UpdateVariantStoreResponse> UpdateVariantStore(UpdateVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/variantStore/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVariantStoreResponse>(),
            UpdateVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Variant Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateVariantStoreResponse"/> of <see cref="UpdateVariantStoreError"/> instance.</returns>
    /// <remarks>
    /// Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Updates a variant store.
    /// </remarks>
    public Task<ApiResult<UpdateVariantStoreResponse, UpdateVariantStoreError>> UpdateVariantStoreAsResult(UpdateVariantStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/variantStore/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVariantStoreResponse>(),
            UpdateVariantStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
