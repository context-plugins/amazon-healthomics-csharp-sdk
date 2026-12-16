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
using AmazonHealthomics.Requests.Operations;

namespace AmazonHealthomics.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Annotation Store Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAnnotationStoreVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAnnotationStoreVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes one or multiple versions of an annotation store.
    /// </remarks>
    public Task<DeleteAnnotationStoreVersionsResponse> DeleteAnnotationStoreVersions(DeleteAnnotationStoreVersionsRequest request,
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
            DeleteAnnotationStoreVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Annotation Store Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAnnotationStoreVersionsResponse"/> of <see cref="DeleteAnnotationStoreVersionsError"/> instance.</returns>
    /// <remarks>
    /// Deletes one or multiple versions of an annotation store.
    /// </remarks>
    public Task<ApiResult<DeleteAnnotationStoreVersionsResponse, DeleteAnnotationStoreVersionsError>> DeleteAnnotationStoreVersionsAsResult(DeleteAnnotationStoreVersionsRequest request,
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
            DeleteAnnotationStoreVersionsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnnotationStoreVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of an annotation store.
    /// </remarks>
    public Task<ListAnnotationStoreVersionsResponse> ListAnnotationStoreVersions(ListAnnotationStoreVersionsRequest request,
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
            ListAnnotationStoreVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Annotation Store Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAnnotationStoreVersionsResponse"/> of <see cref="ListAnnotationStoreVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of an annotation store.
    /// </remarks>
    public Task<ApiResult<ListAnnotationStoreVersionsResponse, ListAnnotationStoreVersionsError>> ListAnnotationStoreVersionsAsResult(ListAnnotationStoreVersionsRequest request,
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
            ListAnnotationStoreVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Shares
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSharesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSharesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the resource shares associated with an account. Use the filter parameter to retrieve a specific subset of the shares.
    /// </remarks>
    public Task<ListSharesResponse> ListShares(ListSharesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/shares"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSharesResponse>(),
            ListSharesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Shares
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSharesResponse"/> of <see cref="ListSharesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the resource shares associated with an account. Use the filter parameter to retrieve a specific subset of the shares.
    /// </remarks>
    public Task<ApiResult<ListSharesResponse, ListSharesError>> ListSharesAsResult(ListSharesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/shares"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSharesResponse>(),
            ListSharesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
