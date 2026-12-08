using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the StartReadSetImportJob operation.
/// </summary>
public sealed record StartReadSetImportJobRequest
{
    /// <summary>
    /// The read set's sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    public SequencestoreImportjobRequest? Body { get; init; }
}
