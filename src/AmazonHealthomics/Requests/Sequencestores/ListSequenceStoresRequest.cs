using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestores;

/// <summary>
/// The inputs of the ListSequenceStores operation.
/// </summary>
public sealed record ListSequenceStoresRequest
{
    /// <summary>
    /// The maximum number of stores to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public SequencestoresRequest? Body { get; init; }
}
