namespace AmazonHealthomics.Requests.Sequencestores;

/// <summary>
/// The inputs of the GetSequenceStore2 operation.
/// </summary>
public sealed record GetSequenceStore2Request
{
    /// <summary>
    /// The store's ID.
    /// </summary>
    public required string Id { get; init; }
}
