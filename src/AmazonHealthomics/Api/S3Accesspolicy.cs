using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonHealthomics.Core;
using AmazonHealthomics.Core.Exceptions;
using AmazonHealthomics.Core.Models;
using AmazonHealthomics.Core.Request;
using AmazonHealthomics.Core.Response;
using AmazonHealthomics.Errors;
using AmazonHealthomics.Models;
using AmazonHealthomics.Requests.S3Accesspolicy;

namespace AmazonHealthomics.Api;

public sealed class S3Accesspolicy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal S3Accesspolicy(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete S3Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteS3AccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an access policy for the specified store.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteS3AccessPolicy(DeleteS3AccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/s3accesspolicy/{s3AccessPointArn}"),
            [new TemplateParam("s3AccessPointArn", request.S3AccessPointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteS3AccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete S3Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteS3AccessPolicyError"/> instance.</returns>
    /// <remarks>
    /// Deletes an access policy for the specified store.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteS3AccessPolicyError>> DeleteS3AccessPolicyAsResult(DeleteS3AccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/s3accesspolicy/{s3AccessPointArn}"),
            [new TemplateParam("s3AccessPointArn", request.S3AccessPointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteS3AccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get S3Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetS3AccessPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetS3AccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details about an access policy on a given store.
    /// </remarks>
    public Task<GetS3AccessPolicyResponse> GetS3AccessPolicy(GetS3AccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/s3accesspolicy/{s3AccessPointArn}"),
            [new TemplateParam("s3AccessPointArn", request.S3AccessPointArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetS3AccessPolicyResponse>(),
            GetS3AccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get S3Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetS3AccessPolicyResponse"/> of <see cref="GetS3AccessPolicyError"/> instance.</returns>
    /// <remarks>
    /// Retrieves details about an access policy on a given store.
    /// </remarks>
    public Task<ApiResult<GetS3AccessPolicyResponse, GetS3AccessPolicyError>> GetS3AccessPolicyAsResult(GetS3AccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/s3accesspolicy/{s3AccessPointArn}"),
            [new TemplateParam("s3AccessPointArn", request.S3AccessPointArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetS3AccessPolicyResponse>(),
            GetS3AccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put S3Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutS3AccessPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutS3AccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds an access policy to the specified store.
    /// </remarks>
    public Task<PutS3AccessPolicyResponse> PutS3AccessPolicy(PutS3AccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/s3accesspolicy/{s3AccessPointArn}"),
            [new TemplateParam("s3AccessPointArn", request.S3AccessPointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutS3AccessPolicyResponse>(),
            PutS3AccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put S3Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutS3AccessPolicyResponse"/> of <see cref="PutS3AccessPolicyError"/> instance.</returns>
    /// <remarks>
    /// Adds an access policy to the specified store.
    /// </remarks>
    public Task<ApiResult<PutS3AccessPolicyResponse, PutS3AccessPolicyError>> PutS3AccessPolicyAsResult(PutS3AccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/s3accesspolicy/{s3AccessPointArn}"),
            [new TemplateParam("s3AccessPointArn", request.S3AccessPointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutS3AccessPolicyResponse>(),
            PutS3AccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
