namespace AmazonHealthomics.Requests.Workflow;

/// <summary>
/// The inputs of the DeleteWorkflow operation.
/// </summary>
public sealed record DeleteWorkflowRequest
{
    /// <summary>
    /// The workflow's ID.
    /// </summary>
    public required string Id { get; init; }
}
