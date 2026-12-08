namespace AmazonHealthomics.Requests.Workflow;

/// <summary>
/// The inputs of the ListWorkflows operation.
/// </summary>
public sealed record ListWorkflowsRequest
{
    /// <summary>
    /// Filter the list by workflow type.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// Filter the list by workflow name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? StartingToken { get; init; }

    /// <summary>
    /// The maximum number of workflows to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
