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
using AmazonHealthomics.Requests.Referencestores;

namespace AmazonHealthomics.Api;

public sealed class Referencestores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Referencestores(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Reference Stores
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReferenceStoresResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReferenceStores2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of reference stores linked to your account and returns their metadata in JSON format. For more information, see Creating a reference store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ListReferenceStoresResponse> ListReferenceStores2(ListReferenceStores2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/referencestores"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReferenceStoresResponse>(),
            ListReferenceStores2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Reference Stores
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReferenceStoresResponse"/> of <see cref="ListReferenceStores2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of reference stores linked to your account and returns their metadata in JSON format. For more information, see Creating a reference store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<ListReferenceStoresResponse, ListReferenceStores2Error>> ListReferenceStores2AsResult(ListReferenceStores2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/referencestores"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReferenceStoresResponse>(),
            ListReferenceStores2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
