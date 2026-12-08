using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the ListReadSetUploadParts operation.
/// </summary>
public sealed record ListReadSetUploadPartsRequest
{
    /// <summary>
    /// The Sequence Store ID used for the multipart uploads.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    /// <summary>
    /// The ID for the initiated multipart upload.
    /// </summary>
    public required string UploadId { get; init; }

    /// <summary>
    /// The maximum number of read set upload parts returned in a page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the response of a previous ListReadSetUploadPartsRequest call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public SequencestoreUploadPartsRequest? Body { get; init; }
}
