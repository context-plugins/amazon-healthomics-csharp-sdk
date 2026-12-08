using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the CreateWorkflowVersion operation.
/// </summary>
public sealed record CreateWorkflowVersionRequest
{
    /// <summary>
    /// The ID of the workflow where you are creating the new version. The workflowId is not the UUID.
    /// </summary>
    public required string WorkflowId { get; init; }

    public WorkflowVersionRequest? Body { get; init; }
}
