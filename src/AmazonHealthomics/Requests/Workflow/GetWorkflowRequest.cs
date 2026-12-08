using System.Collections.Generic;

namespace AmazonHealthomics.Requests.Workflow;

/// <summary>
/// The inputs of the GetWorkflow operation.
/// </summary>
public sealed record GetWorkflowRequest
{
    /// <summary>
    /// The workflow's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The workflow's type.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// The export format for the workflow.
    /// </summary>
    public IReadOnlyList<string>? Export { get; init; }

    /// <summary>
    /// The ID of the workflow owner.
    /// </summary>
    public string? WorkflowOwnerId { get; init; }
}
