using System.Collections.Generic;

namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the GetWorkflowVersion operation.
/// </summary>
public sealed record GetWorkflowVersionRequest
{
    /// <summary>
    /// The workflow's ID. The workflowId is not the UUID.
    /// </summary>
    public required string WorkflowId { get; init; }

    /// <summary>
    /// The workflow version name.
    /// </summary>
    public required string VersionName { get; init; }

    /// <summary>
    /// The workflow's type.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// The export format for the workflow.
    /// </summary>
    public IReadOnlyList<string>? Export { get; init; }

    /// <summary>
    /// The 12-digit account ID of the workflow owner. The workflow owner ID can be retrieved using the GetShare API operation. If you are the workflow owner, you do not need to include this ID.
    /// </summary>
    public string? WorkflowOwnerId { get; init; }
}
