using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Runbatch;

/// <summary>
/// The inputs of the DeleteRunBatch operation.
/// </summary>
public sealed record DeleteRunBatchRequest
{
    public RunBatchDeleteRequest? Body { get; init; }
}
