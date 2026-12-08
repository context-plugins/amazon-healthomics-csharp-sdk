using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the UpdateWorkflowVersion operation.
/// </summary>
public sealed record UpdateWorkflowVersionRequest
{
    /// <summary>
    /// The workflow's ID. The workflowId is not the UUID.
    /// </summary>
    public required string WorkflowId { get; init; }

    /// <summary>
    /// The name of the workflow version.
    /// </summary>
    public required string VersionName { get; init; }

    public WorkflowVersionRequestUpdateWorkflowVersion? Body { get; init; }
}
