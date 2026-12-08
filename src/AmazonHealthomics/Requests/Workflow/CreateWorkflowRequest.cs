using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Workflow;

/// <summary>
/// The inputs of the CreateWorkflow operation.
/// </summary>
public sealed record CreateWorkflowRequest
{
    public WorkflowRequest? Body { get; init; }
}
