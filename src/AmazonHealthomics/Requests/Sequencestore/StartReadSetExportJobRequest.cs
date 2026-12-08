using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the StartReadSetExportJob operation.
/// </summary>
public sealed record StartReadSetExportJobRequest
{
    /// <summary>
    /// The read set's sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    public SequencestoreExportjobRequest? Body { get; init; }
}
