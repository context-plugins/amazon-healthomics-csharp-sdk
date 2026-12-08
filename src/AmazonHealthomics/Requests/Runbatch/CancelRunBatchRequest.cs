using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Runbatch;

/// <summary>
/// The inputs of the CancelRunBatch operation.
/// </summary>
public sealed record CancelRunBatchRequest
{
    public RunBatchCancelRequest? Body { get; init; }
}
