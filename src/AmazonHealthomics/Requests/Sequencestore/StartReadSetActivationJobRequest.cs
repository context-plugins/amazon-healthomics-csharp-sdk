using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the StartReadSetActivationJob operation.
/// </summary>
public sealed record StartReadSetActivationJobRequest
{
    /// <summary>
    /// The read set's sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    public SequencestoreActivationjobRequest? Body { get; init; }
}
