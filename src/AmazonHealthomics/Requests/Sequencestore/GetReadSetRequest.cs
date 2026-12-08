namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the GetReadSet operation.
/// </summary>
public sealed record GetReadSetRequest
{
    /// <summary>
    /// The read set's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The read set's sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    /// <summary>
    /// The part number to retrieve.
    /// </summary>
    public required int PartNumber { get; init; }

    /// <summary>
    /// The file to retrieve.
    /// </summary>
    public string? File { get; init; }
}
