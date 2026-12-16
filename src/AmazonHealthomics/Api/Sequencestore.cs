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
using AmazonHealthomics.Requests.Sequencestore;

namespace AmazonHealthomics.Api;

public sealed class Sequencestore
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Sequencestore(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Abort Multipart Read Set Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AbortMultipartReadSetUploadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a multipart read set upload into a sequence store and returns a response with no body if the operation is successful. To confirm that a multipart read set upload has been stopped, use the ListMultipartReadSetUploads API operation to view all active multipart read set uploads.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AbortMultipartReadSetUpload(AbortMultipartReadSetUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/abort"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AbortMultipartReadSetUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Abort Multipart Read Set Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AbortMultipartReadSetUploadError"/> instance.</returns>
    /// <remarks>
    /// Stops a multipart read set upload into a sequence store and returns a response with no body if the operation is successful. To confirm that a multipart read set upload has been stopped, use the ListMultipartReadSetUploads API operation to view all active multipart read set uploads.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AbortMultipartReadSetUploadError>> AbortMultipartReadSetUploadAsResult(AbortMultipartReadSetUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/abort"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AbortMultipartReadSetUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Read Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteReadSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteReadSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes one or more read sets. If the operation is successful, it returns a response with no body. If there is an error with deleting one of the read sets, the operation returns an error list. If the operation successfully deletes only a subset of files, it will return an error list for the remaining files that fail to be deleted. There is a limit of 100 read sets that can be deleted in each BatchDeleteReadSet API call.
    /// </remarks>
    public Task<BatchDeleteReadSetResponse> BatchDeleteReadSet(BatchDeleteReadSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/readset/batch/delete"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteReadSetResponse>(),
            BatchDeleteReadSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Read Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDeleteReadSetResponse"/> of <see cref="BatchDeleteReadSetError"/> instance.</returns>
    /// <remarks>
    /// Deletes one or more read sets. If the operation is successful, it returns a response with no body. If there is an error with deleting one of the read sets, the operation returns an error list. If the operation successfully deletes only a subset of files, it will return an error list for the remaining files that fail to be deleted. There is a limit of 100 read sets that can be deleted in each BatchDeleteReadSet API call.
    /// </remarks>
    public Task<ApiResult<BatchDeleteReadSetResponse, BatchDeleteReadSetError>> BatchDeleteReadSetAsResult(BatchDeleteReadSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/readset/batch/delete"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteReadSetResponse>(),
            BatchDeleteReadSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Complete Multipart Read Set Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CompleteMultipartReadSetUploadResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompleteMultipartReadSetUploadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Completes a multipart read set upload into a sequence store after you have initiated the upload process with CreateMultipartReadSetUpload and uploaded all read set parts using UploadReadSetPart. You must specify the parts you uploaded using the parts parameter. If the operation is successful, it returns the read set ID(s) of the uploaded read set(s). For more information, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<CompleteMultipartReadSetUploadResponse> CompleteMultipartReadSetUpload(CompleteMultipartReadSetUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/complete"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CompleteMultipartReadSetUploadResponse>(),
            CompleteMultipartReadSetUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Complete Multipart Read Set Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CompleteMultipartReadSetUploadResponse"/> of <see cref="CompleteMultipartReadSetUploadError"/> instance.</returns>
    /// <remarks>
    /// Completes a multipart read set upload into a sequence store after you have initiated the upload process with CreateMultipartReadSetUpload and uploaded all read set parts using UploadReadSetPart. You must specify the parts you uploaded using the parts parameter. If the operation is successful, it returns the read set ID(s) of the uploaded read set(s). For more information, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<CompleteMultipartReadSetUploadResponse, CompleteMultipartReadSetUploadError>> CompleteMultipartReadSetUploadAsResult(CompleteMultipartReadSetUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/complete"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CompleteMultipartReadSetUploadResponse>(),
            CompleteMultipartReadSetUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Multipart Read Set Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMultipartReadSetUploadResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMultipartReadSetUploadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiates a multipart read set upload for uploading partitioned source files into a sequence store. You can directly import source files from an EC2 instance and other local compute, or from an S3 bucket. To separate these source files into parts, use the split operation. Each part cannot be larger than 100 MB. If the operation is successful, it provides an uploadId which is required by the UploadReadSetPart API operation to upload parts into a sequence store. To continue uploading a multipart read set into your sequence store, you must use the UploadReadSetPart API operation to upload each part individually following the steps below: Specify the uploadId obtained from the previous call to CreateMultipartReadSetUpload. Upload parts for that uploadId. When you have finished uploading parts, use the CompleteMultipartReadSetUpload API to complete the multipart read set upload and to retrieve the final read set IDs in the response. To learn more about creating parts and the split operation, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<CreateMultipartReadSetUploadResponse> CreateMultipartReadSetUpload(CreateMultipartReadSetUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/upload"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMultipartReadSetUploadResponse>(),
            CreateMultipartReadSetUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Multipart Read Set Upload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateMultipartReadSetUploadResponse"/> of <see cref="CreateMultipartReadSetUploadError"/> instance.</returns>
    /// <remarks>
    /// Initiates a multipart read set upload for uploading partitioned source files into a sequence store. You can directly import source files from an EC2 instance and other local compute, or from an S3 bucket. To separate these source files into parts, use the split operation. Each part cannot be larger than 100 MB. If the operation is successful, it provides an uploadId which is required by the UploadReadSetPart API operation to upload parts into a sequence store. To continue uploading a multipart read set into your sequence store, you must use the UploadReadSetPart API operation to upload each part individually following the steps below: Specify the uploadId obtained from the previous call to CreateMultipartReadSetUpload. Upload parts for that uploadId. When you have finished uploading parts, use the CompleteMultipartReadSetUpload API to complete the multipart read set upload and to retrieve the final read set IDs in the response. To learn more about creating parts and the split operation, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<CreateMultipartReadSetUploadResponse, CreateMultipartReadSetUploadError>> CreateMultipartReadSetUploadAsResult(CreateMultipartReadSetUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/upload"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMultipartReadSetUploadResponse>(),
            CreateMultipartReadSetUploadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Sequence Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSequenceStoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSequenceStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a sequence store and returns its metadata. Sequence stores are used to store sequence data files called read sets that are saved in FASTQ, BAM, uBAM, or CRAM formats. For aligned formats (BAM and CRAM), a sequence store can only use one reference genome. For unaligned formats (FASTQ and uBAM), a reference genome is not required. You can create multiple sequence stores per region per account. The following are optional parameters you can specify for your sequence store: Use s3AccessConfig to configure your sequence store with S3 access logs (recommended). Use sseConfig to define your own KMS key for encryption. Use eTagAlgorithmFamily to define which algorithm to use for the HealthOmics eTag on objects. Use fallbackLocation to define a backup location for storing files that have failed a direct upload. Use propagatedSetLevelTags to configure tags that propagate to all objects in your store. For more information, see Creating a HealthOmics sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<CreateSequenceStoreResponse> CreateSequenceStore(CreateSequenceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSequenceStoreResponse>(),
            CreateSequenceStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Sequence Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSequenceStoreResponse"/> of <see cref="CreateSequenceStoreError"/> instance.</returns>
    /// <remarks>
    /// Creates a sequence store and returns its metadata. Sequence stores are used to store sequence data files called read sets that are saved in FASTQ, BAM, uBAM, or CRAM formats. For aligned formats (BAM and CRAM), a sequence store can only use one reference genome. For unaligned formats (FASTQ and uBAM), a reference genome is not required. You can create multiple sequence stores per region per account. The following are optional parameters you can specify for your sequence store: Use s3AccessConfig to configure your sequence store with S3 access logs (recommended). Use sseConfig to define your own KMS key for encryption. Use eTagAlgorithmFamily to define which algorithm to use for the HealthOmics eTag on objects. Use fallbackLocation to define a backup location for storing files that have failed a direct upload. Use propagatedSetLevelTags to configure tags that propagate to all objects in your store. For more information, see Creating a HealthOmics sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<CreateSequenceStoreResponse, CreateSequenceStoreError>> CreateSequenceStoreAsResult(CreateSequenceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSequenceStoreResponse>(),
            CreateSequenceStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Sequence Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSequenceStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a sequence store and returns a response with no body if the operation is successful. You can only delete a sequence store when it does not contain any read sets. Use the BatchDeleteReadSet API operation to ensure that all read sets in the sequence store are deleted. When a sequence store is deleted, all tags associated with the store are also deleted. For more information, see Deleting HealthOmics reference and sequence stores in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteSequenceStore(DeleteSequenceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteSequenceStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Sequence Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteSequenceStoreError"/> instance.</returns>
    /// <remarks>
    /// Deletes a sequence store and returns a response with no body if the operation is successful. You can only delete a sequence store when it does not contain any read sets. Use the BatchDeleteReadSet API operation to ensure that all read sets in the sequence store are deleted. When a sequence store is deleted, all tags associated with the store are also deleted. For more information, see Deleting HealthOmics reference and sequence stores in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSequenceStoreError>> DeleteSequenceStoreAsResult(DeleteSequenceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteSequenceStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReadSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReadSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information from parts of a read set and returns the read set in the same format that it was uploaded. You must have read sets uploaded to your sequence store in order to run this operation.
    /// </remarks>
    public Task<GetReadSetResponse> GetReadSet(GetReadSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/readset/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("partNumber", request.PartNumber), new Param("file", request.File)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetResponse>(),
            GetReadSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetReadSetResponse"/> of <see cref="GetReadSetError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed information from parts of a read set and returns the read set in the same format that it was uploaded. You must have read sets uploaded to your sequence store in order to run this operation.
    /// </remarks>
    public Task<ApiResult<GetReadSetResponse, GetReadSetError>> GetReadSetAsResult(GetReadSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/readset/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("partNumber", request.PartNumber), new Param("file", request.File)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetResponse>(),
            GetReadSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Activation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReadSetActivationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReadSetActivationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about the status of a read set activation job in JSON format.
    /// </remarks>
    public Task<GetReadSetActivationJobResponse> GetReadSetActivationJob(GetReadSetActivationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/activationjob/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetActivationJobResponse>(),
            GetReadSetActivationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Activation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetReadSetActivationJobResponse"/> of <see cref="GetReadSetActivationJobError"/> instance.</returns>
    /// <remarks>
    /// Returns detailed information about the status of a read set activation job in JSON format.
    /// </remarks>
    public Task<ApiResult<GetReadSetActivationJobResponse, GetReadSetActivationJobError>> GetReadSetActivationJobAsResult(GetReadSetActivationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/activationjob/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetActivationJobResponse>(),
            GetReadSetActivationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReadSetExportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReadSetExportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves status information about a read set export job and returns the data in JSON format. Use this operation to actively monitor the progress of an export job.
    /// </remarks>
    public Task<GetReadSetExportJobResponse> GetReadSetExportJob(GetReadSetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/exportjob/{id}"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetExportJobResponse>(),
            GetReadSetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetReadSetExportJobResponse"/> of <see cref="GetReadSetExportJobError"/> instance.</returns>
    /// <remarks>
    /// Retrieves status information about a read set export job and returns the data in JSON format. Use this operation to actively monitor the progress of an export job.
    /// </remarks>
    public Task<ApiResult<GetReadSetExportJobResponse, GetReadSetExportJobError>> GetReadSetExportJobAsResult(GetReadSetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/exportjob/{id}"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetExportJobResponse>(),
            GetReadSetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Import Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReadSetImportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReadSetImportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets detailed and status information about a read set import job and returns the data in JSON format.
    /// </remarks>
    public Task<GetReadSetImportJobResponse> GetReadSetImportJob(GetReadSetImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/importjob/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetImportJobResponse>(),
            GetReadSetImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Import Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetReadSetImportJobResponse"/> of <see cref="GetReadSetImportJobError"/> instance.</returns>
    /// <remarks>
    /// Gets detailed and status information about a read set import job and returns the data in JSON format.
    /// </remarks>
    public Task<ApiResult<GetReadSetImportJobResponse, GetReadSetImportJobError>> GetReadSetImportJobAsResult(GetReadSetImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/importjob/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetImportJobResponse>(),
            GetReadSetImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReadSetMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReadSetMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the metadata for a read set from a sequence store in JSON format. This operation does not return tags. To retrieve the list of tags for a read set, use the ListTagsForResource API operation.
    /// </remarks>
    public Task<GetReadSetMetadataResponse> GetReadSetMetadata(GetReadSetMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/readset/{id}/metadata"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetMetadataResponse>(),
            GetReadSetMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Read Set Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetReadSetMetadataResponse"/> of <see cref="GetReadSetMetadataError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the metadata for a read set from a sequence store in JSON format. This operation does not return tags. To retrieve the list of tags for a read set, use the ListTagsForResource API operation.
    /// </remarks>
    public Task<ApiResult<GetReadSetMetadataResponse, GetReadSetMetadataError>> GetReadSetMetadataAsResult(GetReadSetMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/readset/{id}/metadata"),
            [new TemplateParam("id", request.Id), new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReadSetMetadataResponse>(),
            GetReadSetMetadataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sequence Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSequenceStoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSequenceStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves metadata for a sequence store using its ID and returns it in JSON format.
    /// </remarks>
    public Task<GetSequenceStoreResponse> GetSequenceStore(GetSequenceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSequenceStoreResponse>(),
            GetSequenceStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sequence Store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSequenceStoreResponse"/> of <see cref="GetSequenceStoreError"/> instance.</returns>
    /// <remarks>
    /// Retrieves metadata for a sequence store using its ID and returns it in JSON format.
    /// </remarks>
    public Task<ApiResult<GetSequenceStoreResponse, GetSequenceStoreError>> GetSequenceStoreAsResult(GetSequenceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSequenceStoreResponse>(),
            GetSequenceStoreError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Multipart Read Set Uploads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMultipartReadSetUploadsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMultipartReadSetUploadsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists in-progress multipart read set uploads for a sequence store and returns it in a JSON formatted output. Multipart read set uploads are initiated by the CreateMultipartReadSetUploads API operation. This operation returns a response with no body when the upload is complete.
    /// </remarks>
    public Task<ListMultipartReadSetUploadsResponse> ListMultipartReadSetUploads(ListMultipartReadSetUploadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/uploads"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListMultipartReadSetUploadsResponse>(),
            ListMultipartReadSetUploadsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Multipart Read Set Uploads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMultipartReadSetUploadsResponse"/> of <see cref="ListMultipartReadSetUploadsError"/> instance.</returns>
    /// <remarks>
    /// Lists in-progress multipart read set uploads for a sequence store and returns it in a JSON formatted output. Multipart read set uploads are initiated by the CreateMultipartReadSetUploads API operation. This operation returns a response with no body when the upload is complete.
    /// </remarks>
    public Task<ApiResult<ListMultipartReadSetUploadsResponse, ListMultipartReadSetUploadsError>> ListMultipartReadSetUploadsAsResult(ListMultipartReadSetUploadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/uploads"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListMultipartReadSetUploadsResponse>(),
            ListMultipartReadSetUploadsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Activation Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReadSetActivationJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReadSetActivationJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of read set activation jobs and returns the metadata in a JSON formatted output. To extract metadata from a read set activation job, use the GetReadSetActivationJob API operation.
    /// </remarks>
    public Task<ListReadSetActivationJobsResponse> ListReadSetActivationJobs(ListReadSetActivationJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/activationjobs"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetActivationJobsResponse>(),
            ListReadSetActivationJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Activation Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReadSetActivationJobsResponse"/> of <see cref="ListReadSetActivationJobsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of read set activation jobs and returns the metadata in a JSON formatted output. To extract metadata from a read set activation job, use the GetReadSetActivationJob API operation.
    /// </remarks>
    public Task<ApiResult<ListReadSetActivationJobsResponse, ListReadSetActivationJobsError>> ListReadSetActivationJobsAsResult(ListReadSetActivationJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/activationjobs"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetActivationJobsResponse>(),
            ListReadSetActivationJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Export Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReadSetExportJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReadSetExportJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of read set export jobs in a JSON formatted response. This API operation is used to check the status of a read set export job initiated by the StartReadSetExportJob API operation.
    /// </remarks>
    public Task<ListReadSetExportJobsResponse> ListReadSetExportJobs(ListReadSetExportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/exportjobs"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetExportJobsResponse>(),
            ListReadSetExportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Export Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReadSetExportJobsResponse"/> of <see cref="ListReadSetExportJobsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of read set export jobs in a JSON formatted response. This API operation is used to check the status of a read set export job initiated by the StartReadSetExportJob API operation.
    /// </remarks>
    public Task<ApiResult<ListReadSetExportJobsResponse, ListReadSetExportJobsError>> ListReadSetExportJobsAsResult(ListReadSetExportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/exportjobs"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetExportJobsResponse>(),
            ListReadSetExportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Import Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReadSetImportJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReadSetImportJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of read set import jobs and returns the data in JSON format.
    /// </remarks>
    public Task<ListReadSetImportJobsResponse> ListReadSetImportJobs(ListReadSetImportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/importjobs"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetImportJobsResponse>(),
            ListReadSetImportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Import Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReadSetImportJobsResponse"/> of <see cref="ListReadSetImportJobsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of read set import jobs and returns the data in JSON format.
    /// </remarks>
    public Task<ApiResult<ListReadSetImportJobsResponse, ListReadSetImportJobsError>> ListReadSetImportJobsAsResult(ListReadSetImportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/importjobs"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetImportJobsResponse>(),
            ListReadSetImportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Upload Parts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReadSetUploadPartsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReadSetUploadPartsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all parts in a multipart read set upload for a sequence store and returns the metadata in a JSON formatted output.
    /// </remarks>
    public Task<ListReadSetUploadPartsResponse> ListReadSetUploadParts(ListReadSetUploadPartsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/parts"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetUploadPartsResponse>(),
            ListReadSetUploadPartsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Set Upload Parts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReadSetUploadPartsResponse"/> of <see cref="ListReadSetUploadPartsError"/> instance.</returns>
    /// <remarks>
    /// Lists all parts in a multipart read set upload for a sequence store and returns the metadata in a JSON formatted output.
    /// </remarks>
    public Task<ApiResult<ListReadSetUploadPartsResponse, ListReadSetUploadPartsError>> ListReadSetUploadPartsAsResult(ListReadSetUploadPartsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/parts"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetUploadPartsResponse>(),
            ListReadSetUploadPartsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReadSetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReadSetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of read sets from a sequence store ID and returns the metadata in JSON format.
    /// </remarks>
    public Task<ListReadSetsResponse> ListReadSets(ListReadSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/readsets"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetsResponse>(),
            ListReadSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Read Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReadSetsResponse"/> of <see cref="ListReadSetsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of read sets from a sequence store ID and returns the metadata in JSON format.
    /// </remarks>
    public Task<ApiResult<ListReadSetsResponse, ListReadSetsError>> ListReadSetsAsResult(ListReadSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/readsets"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListReadSetsResponse>(),
            ListReadSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Read Set Activation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartReadSetActivationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartReadSetActivationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Activates an archived read set and returns its metadata in a JSON formatted output. Amazon Web Services HealthOmics automatically archives unused read sets after 30 days. To monitor the status of your read set activation job, use the GetReadSetActivationJob operation. To learn more, see Activating read sets in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<StartReadSetActivationJobResponse> StartReadSetActivationJob(StartReadSetActivationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/activationjob"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartReadSetActivationJobResponse>(),
            StartReadSetActivationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Read Set Activation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartReadSetActivationJobResponse"/> of <see cref="StartReadSetActivationJobError"/> instance.</returns>
    /// <remarks>
    /// Activates an archived read set and returns its metadata in a JSON formatted output. Amazon Web Services HealthOmics automatically archives unused read sets after 30 days. To monitor the status of your read set activation job, use the GetReadSetActivationJob operation. To learn more, see Activating read sets in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<StartReadSetActivationJobResponse, StartReadSetActivationJobError>> StartReadSetActivationJobAsResult(StartReadSetActivationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/activationjob"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartReadSetActivationJobResponse>(),
            StartReadSetActivationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Read Set Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartReadSetExportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartReadSetExportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a read set export job. When the export job is finished, the read set is exported to an Amazon S3 bucket which can be retrieved using the GetReadSetExportJob API operation. To monitor the status of the export job, use the ListReadSetExportJobs API operation.
    /// </remarks>
    public Task<StartReadSetExportJobResponse> StartReadSetExportJob(StartReadSetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/exportjob"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartReadSetExportJobResponse>(),
            StartReadSetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Read Set Export Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartReadSetExportJobResponse"/> of <see cref="StartReadSetExportJobError"/> instance.</returns>
    /// <remarks>
    /// Starts a read set export job. When the export job is finished, the read set is exported to an Amazon S3 bucket which can be retrieved using the GetReadSetExportJob API operation. To monitor the status of the export job, use the ListReadSetExportJobs API operation.
    /// </remarks>
    public Task<ApiResult<StartReadSetExportJobResponse, StartReadSetExportJobError>> StartReadSetExportJobAsResult(StartReadSetExportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/exportjob"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartReadSetExportJobResponse>(),
            StartReadSetExportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Read Set Import Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartReadSetImportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartReadSetImportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Imports a read set from the sequence store. Read set import jobs support a maximum of 100 read sets of different types. Monitor the progress of your read set import job by calling the GetReadSetImportJob API operation.
    /// </remarks>
    public Task<StartReadSetImportJobResponse> StartReadSetImportJob(StartReadSetImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/importjob"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartReadSetImportJobResponse>(),
            StartReadSetImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Read Set Import Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartReadSetImportJobResponse"/> of <see cref="StartReadSetImportJobError"/> instance.</returns>
    /// <remarks>
    /// Imports a read set from the sequence store. Read set import jobs support a maximum of 100 read sets of different types. Monitor the progress of your read set import job by calling the GetReadSetImportJob API operation.
    /// </remarks>
    public Task<ApiResult<StartReadSetImportJobResponse, StartReadSetImportJobError>> StartReadSetImportJobAsResult(StartReadSetImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/importjob"),
            [new TemplateParam("sequenceStoreId", request.SequenceStoreId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartReadSetImportJobResponse>(),
            StartReadSetImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload Read Set Part
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UploadReadSetPartResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadReadSetPartError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Uploads a specific part of a read set into a sequence store. When you a upload a read set part with a part number that already exists, the new part replaces the existing one. This operation returns a JSON formatted response containing a string identifier that is used to confirm that parts are being added to the intended upload. For more information, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<UploadReadSetPartResponse> UploadReadSetPart(UploadReadSetPartRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/part"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [new Param("partSource", request.PartSource), new Param("partNumber", request.PartNumber)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UploadReadSetPartResponse>(),
            UploadReadSetPartError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload Read Set Part
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UploadReadSetPartResponse"/> of <see cref="UploadReadSetPartError"/> instance.</returns>
    /// <remarks>
    /// Uploads a specific part of a read set into a sequence store. When you a upload a read set part with a part number that already exists, the new part replaces the existing one. This operation returns a JSON formatted response containing a string identifier that is used to confirm that parts are being added to the intended upload. For more information, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.
    /// </remarks>
    public Task<ApiResult<UploadReadSetPartResponse, UploadReadSetPartError>> UploadReadSetPartAsResult(UploadReadSetPartRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sequencestore/{sequenceStoreId}/upload/{uploadId}/part"),
            [
                new TemplateParam("sequenceStoreId", request.SequenceStoreId),
                new TemplateParam("uploadId", request.UploadId),
            ],
            [new Param("partSource", request.PartSource), new Param("partNumber", request.PartNumber)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UploadReadSetPartResponse>(),
            UploadReadSetPartError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
