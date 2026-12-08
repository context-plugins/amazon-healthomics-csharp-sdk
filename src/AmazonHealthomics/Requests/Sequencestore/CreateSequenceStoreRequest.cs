using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the CreateSequenceStore operation.
/// </summary>
public sealed record CreateSequenceStoreRequest
{
    public SequencestoreRequest? Body { get; init; }
}
