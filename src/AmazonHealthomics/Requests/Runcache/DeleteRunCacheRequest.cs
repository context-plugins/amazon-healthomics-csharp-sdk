namespace AmazonHealthomics.Requests.Runcache;

/// <summary>
/// The inputs of the DeleteRunCache operation.
/// </summary>
public sealed record DeleteRunCacheRequest
{
    /// <summary>
    /// Run cache identifier for the cache you want to delete.
    /// </summary>
    public required string Id { get; init; }
}
