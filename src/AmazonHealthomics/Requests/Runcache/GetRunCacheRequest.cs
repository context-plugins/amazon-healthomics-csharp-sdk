namespace AmazonHealthomics.Requests.Runcache;

/// <summary>
/// The inputs of the GetRunCache operation.
/// </summary>
public sealed record GetRunCacheRequest
{
    /// <summary>
    /// The identifier of the run cache to retrieve.
    /// </summary>
    public required string Id { get; init; }
}
