namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the ListRuns operation.
/// </summary>
public sealed record ListRunsRequest
{
    /// <summary>
    /// Filter the list by run name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Filter the list by run group ID.
    /// </summary>
    public string? RunGroupId { get; init; }

    /// <summary>
    /// Filter by batch ID.
    /// </summary>
    public string? BatchId { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? StartingToken { get; init; }

    /// <summary>
    /// The maximum number of runs to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The status of a run.
    /// </summary>
    public string? Status { get; init; }
}
