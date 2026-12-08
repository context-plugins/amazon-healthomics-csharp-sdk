namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the DeleteWorkflowVersion operation.
/// </summary>
public sealed record DeleteWorkflowVersionRequest
{
    /// <summary>
    /// The workflow's ID.
    /// </summary>
    public required string WorkflowId { get; init; }

    /// <summary>
    /// The workflow version name.
    /// </summary>
    public required string VersionName { get; init; }
}
