using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Runcache;

/// <summary>
/// The inputs of the UpdateRunCache operation.
/// </summary>
public sealed record UpdateRunCacheRequest
{
    /// <summary>
    /// The identifier of the run cache you want to update.
    /// </summary>
    public required string Id { get; init; }

    public RunCacheRequestUpdateRunCache? Body { get; init; }
}
