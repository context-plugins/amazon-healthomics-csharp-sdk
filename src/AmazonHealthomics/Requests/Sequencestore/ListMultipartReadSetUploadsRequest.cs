namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the ListMultipartReadSetUploads operation.
/// </summary>
public sealed record ListMultipartReadSetUploadsRequest
{
    /// <summary>
    /// The Sequence Store ID used for the multipart uploads.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    /// <summary>
    /// The maximum number of multipart uploads returned in a page.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the response of a previous ListMultipartReadSetUploads call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
