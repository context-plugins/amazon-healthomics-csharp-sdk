using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the BatchDeleteReadSet operation.
/// </summary>
public sealed record BatchDeleteReadSetRequest
{
    /// <summary>
    /// The read sets' sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    public SequencestoreReadsetBatchDeleteRequest? Body { get; init; }
}
