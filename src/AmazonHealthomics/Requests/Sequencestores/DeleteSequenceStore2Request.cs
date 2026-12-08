namespace AmazonHealthomics.Requests.Sequencestores;

/// <summary>
/// The inputs of the DeleteSequenceStore2 operation.
/// </summary>
public sealed record DeleteSequenceStore2Request
{
    /// <summary>
    /// The sequence store's ID.
    /// </summary>
    public required string Id { get; init; }
}
