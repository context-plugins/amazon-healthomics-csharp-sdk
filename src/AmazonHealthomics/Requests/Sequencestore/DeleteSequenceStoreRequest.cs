namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the DeleteSequenceStore operation.
/// </summary>
public sealed record DeleteSequenceStoreRequest
{
    /// <summary>
    /// The sequence store's ID.
    /// </summary>
    public required string Id { get; init; }
}
