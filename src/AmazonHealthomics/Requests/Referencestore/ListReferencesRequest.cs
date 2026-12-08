using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the ListReferences operation.
/// </summary>
public sealed record ListReferencesRequest
{
    /// <summary>
    /// The references' reference store ID.
    /// </summary>
    public required string ReferenceStoreId { get; init; }

    /// <summary>
    /// The maximum number of references to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public ReferencestoreReferencesRequest? Body { get; init; }
}
