namespace AmazonHealthomics.Requests.RunGroup;

/// <summary>
/// The inputs of the DeleteRunGroup operation.
/// </summary>
public sealed record DeleteRunGroupRequest
{
    /// <summary>
    /// The run group's ID.
    /// </summary>
    public required string Id { get; init; }
}
