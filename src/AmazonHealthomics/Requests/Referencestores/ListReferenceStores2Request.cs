using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Referencestores;

/// <summary>
/// The inputs of the ListReferenceStores2 operation.
/// </summary>
public sealed record ListReferenceStores2Request
{
    /// <summary>
    /// The maximum number of stores to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public ReferencestoresRequest? Body { get; init; }
}
