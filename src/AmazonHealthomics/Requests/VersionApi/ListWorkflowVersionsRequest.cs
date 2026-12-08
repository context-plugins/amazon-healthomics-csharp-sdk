namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the ListWorkflowVersions operation.
/// </summary>
public sealed record ListWorkflowVersionsRequest
{
    /// <summary>
    /// The workflow's ID. The workflowId is not the UUID.
    /// </summary>
    public required string WorkflowId { get; init; }

    /// <summary>
    /// The workflow type.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// The 12-digit account ID of the workflow owner. The workflow owner ID can be retrieved using the GetShare API operation. If you are the workflow owner, you do not need to include this ID.
    /// </summary>
    public string? WorkflowOwnerId { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? StartingToken { get; init; }

    /// <summary>
    /// The maximum number of workflows to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
