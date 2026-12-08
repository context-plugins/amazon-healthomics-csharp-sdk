namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the ListRunTasks operation.
/// </summary>
public sealed record ListRunTasksRequest
{
    /// <summary>
    /// The run's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Filter the list by status.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? StartingToken { get; init; }

    /// <summary>
    /// The maximum number of run tasks to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
