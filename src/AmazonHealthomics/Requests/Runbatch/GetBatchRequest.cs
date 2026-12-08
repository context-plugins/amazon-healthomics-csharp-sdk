namespace AmazonHealthomics.Requests.Runbatch;

/// <summary>
/// The inputs of the GetBatch operation.
/// </summary>
public sealed record GetBatchRequest
{
    /// <summary>
    /// The identifier portion of the run batch ARN.
    /// </summary>
    public required string BatchId { get; init; }
}
