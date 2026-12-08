using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestores;

/// <summary>
/// The inputs of the UpdateSequenceStore operation.
/// </summary>
public sealed record UpdateSequenceStoreRequest
{
    /// <summary>
    /// The ID of the sequence store.
    /// </summary>
    public required string Id { get; init; }

    public SequencestoreRequestUpdateSequenceStore? Body { get; init; }
}
