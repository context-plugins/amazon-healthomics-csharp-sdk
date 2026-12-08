namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the GetReadSetMetadata operation.
/// </summary>
public sealed record GetReadSetMetadataRequest
{
    /// <summary>
    /// The read set's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The read set's sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }
}
