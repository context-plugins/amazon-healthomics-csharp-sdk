namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the UploadReadSetPart operation.
/// </summary>
public sealed record UploadReadSetPartRequest
{
    /// <summary>
    /// The Sequence Store ID used for the multipart upload.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    /// <summary>
    /// The ID for the initiated multipart upload.
    /// </summary>
    public required string UploadId { get; init; }

    /// <summary>
    /// The source file for an upload part.
    /// </summary>
    public required string PartSource { get; init; }

    /// <summary>
    /// The number of the part being uploaded.
    /// </summary>
    public required int PartNumber { get; init; }

    public string? Body { get; init; }
}
