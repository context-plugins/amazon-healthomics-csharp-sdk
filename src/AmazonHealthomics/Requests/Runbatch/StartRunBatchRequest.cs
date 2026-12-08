using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Runbatch;

/// <summary>
/// The inputs of the StartRunBatch operation.
/// </summary>
public sealed record StartRunBatchRequest
{
    public RunBatchRequest? Body { get; init; }
}
