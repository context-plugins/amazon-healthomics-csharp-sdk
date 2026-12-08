namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the GetReadSetActivationJob operation.
/// </summary>
public sealed record GetReadSetActivationJobRequest
{
    /// <summary>
    /// The job's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The job's sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }
}
