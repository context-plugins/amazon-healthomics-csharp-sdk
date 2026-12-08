namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the AbortMultipartReadSetUpload operation.
/// </summary>
public sealed record AbortMultipartReadSetUploadRequest
{
    /// <summary>
    /// The sequence store ID for the store involved in the multipart upload.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    /// <summary>
    /// The ID for the multipart upload.
    /// </summary>
    public required string UploadId { get; init; }
}
