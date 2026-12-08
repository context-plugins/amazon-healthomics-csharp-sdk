using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestores;

/// <summary>
/// The inputs of the CreateSequenceStore2 operation.
/// </summary>
public sealed record CreateSequenceStore2Request
{
    public SequencestoreRequest? Body { get; init; }
}
