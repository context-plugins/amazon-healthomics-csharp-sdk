namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the GetSequenceStore operation.
/// </summary>
public sealed record GetSequenceStoreRequest
{
    /// <summary>
    /// The store's ID.
    /// </summary>
    public required string Id { get; init; }
}
