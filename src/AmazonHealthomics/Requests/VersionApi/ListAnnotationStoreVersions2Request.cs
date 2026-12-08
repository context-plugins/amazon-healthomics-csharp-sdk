using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the ListAnnotationStoreVersions2 operation.
/// </summary>
public sealed record ListAnnotationStoreVersions2Request
{
    /// <summary>
    /// The name of an annotation store.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The maximum number of annotation store versions to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specifies the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public AnnotationStoreVersionsRequest? Body { get; init; }
}
