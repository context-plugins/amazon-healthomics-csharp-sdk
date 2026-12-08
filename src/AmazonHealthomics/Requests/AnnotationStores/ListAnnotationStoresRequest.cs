using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.AnnotationStores;

/// <summary>
/// The inputs of the ListAnnotationStores operation.
/// </summary>
public sealed record ListAnnotationStoresRequest
{
    /// <summary>
    /// The maximum number of stores to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public AnnotationStoresRequest? Body { get; init; }
}
