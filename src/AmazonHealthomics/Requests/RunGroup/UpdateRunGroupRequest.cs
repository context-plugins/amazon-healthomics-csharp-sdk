using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.RunGroup;

/// <summary>
/// The inputs of the UpdateRunGroup operation.
/// </summary>
public sealed record UpdateRunGroupRequest
{
    /// <summary>
    /// The group's ID.
    /// </summary>
    public required string Id { get; init; }

    public RunGroupRequestUpdateRunGroup? Body { get; init; }
}
