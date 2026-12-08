using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the CreateMultipartReadSetUpload operation.
/// </summary>
public sealed record CreateMultipartReadSetUploadRequest
{
    /// <summary>
    /// The sequence store ID for the store that is the destination of the multipart uploads.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    public SequencestoreUploadRequest? Body { get; init; }
}
