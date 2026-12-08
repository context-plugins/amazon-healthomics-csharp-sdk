namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the CancelRun operation.
/// </summary>
public sealed record CancelRunRequest
{
    /// <summary>
    /// The run's ID.
    /// </summary>
    public required string Id { get; init; }
}
