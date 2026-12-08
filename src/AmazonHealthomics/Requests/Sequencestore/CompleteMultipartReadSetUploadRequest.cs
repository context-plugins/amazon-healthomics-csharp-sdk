using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the CompleteMultipartReadSetUpload operation.
/// </summary>
public sealed record CompleteMultipartReadSetUploadRequest
{
    /// <summary>
    /// The sequence store ID for the store involved in the multipart upload.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    /// <summary>
    /// The ID for the multipart upload.
    /// </summary>
    public required string UploadId { get; init; }

    public SequencestoreUploadCompleteRequest? Body { get; init; }
}
