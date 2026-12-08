namespace AmazonHealthomics.Requests.Runbatch;

/// <summary>
/// The inputs of the DeleteBatch operation.
/// </summary>
public sealed record DeleteBatchRequest
{
    /// <summary>
    /// The identifier portion of the run batch ARN.
    /// </summary>
    public required string BatchId { get; init; }
}
