using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Operations;

/// <summary>
/// The inputs of the ListShares operation.
/// </summary>
public sealed record ListSharesRequest
{
    /// <summary>
    /// Next token returned in the response of a previous ListReadSetUploadPartsRequest call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of shares to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    public SharesRequest? Body { get; init; }
}
