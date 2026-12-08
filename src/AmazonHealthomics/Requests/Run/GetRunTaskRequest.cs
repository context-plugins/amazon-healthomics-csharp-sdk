namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the GetRunTask operation.
/// </summary>
public sealed record GetRunTaskRequest
{
    /// <summary>
    /// The workflow run ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The task's ID.
    /// </summary>
    public required string TaskId { get; init; }
}
