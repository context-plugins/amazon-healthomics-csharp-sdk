namespace AmazonHealthomics.Requests.RunGroup;

/// <summary>
/// The inputs of the GetRunGroup operation.
/// </summary>
public sealed record GetRunGroupRequest
{
    /// <summary>
    /// The group's ID.
    /// </summary>
    public required string Id { get; init; }
}
