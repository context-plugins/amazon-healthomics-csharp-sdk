using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Workflow;

/// <summary>
/// The inputs of the UpdateWorkflow operation.
/// </summary>
public sealed record UpdateWorkflowRequest
{
    /// <summary>
    /// The workflow's ID.
    /// </summary>
    public required string Id { get; init; }

    public WorkflowRequestUpdateWorkflow? Body { get; init; }
}
