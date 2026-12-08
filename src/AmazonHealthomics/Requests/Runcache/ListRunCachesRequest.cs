namespace AmazonHealthomics.Requests.Runcache;

/// <summary>
/// The inputs of the ListRunCaches operation.
/// </summary>
public sealed record ListRunCachesRequest
{
    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Optional pagination token returned from a prior call to the ListRunCaches API operation.
    /// </summary>
    public string? StartingToken { get; init; }
}
