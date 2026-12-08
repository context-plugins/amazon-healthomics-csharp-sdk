namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the DeleteRun operation.
/// </summary>
public sealed record DeleteRunRequest
{
    /// <summary>
    /// The run's ID.
    /// </summary>
    public required string Id { get; init; }
}
