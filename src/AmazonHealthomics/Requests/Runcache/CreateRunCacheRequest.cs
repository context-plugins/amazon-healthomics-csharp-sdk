using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Runcache;

/// <summary>
/// The inputs of the CreateRunCache operation.
/// </summary>
public sealed record CreateRunCacheRequest
{
    public RunCacheRequest? Body { get; init; }
}
