namespace AmazonHealthomics.Requests.Runbatch;

/// <summary>
/// The inputs of the ListBatch operation.
/// </summary>
public sealed record ListBatchRequest
{
    /// <summary>
    /// The maximum number of batches to return. If not specified, defaults to 100.
    /// </summary>
    public int? MaxItems { get; init; }

    /// <summary>
    /// A pagination token returned from a prior ListBatch call.
    /// </summary>
    public string? StartingToken { get; init; }

    /// <summary>
    /// Filter batches by status.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Filter batches by name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Filter batches by run group ID.
    /// </summary>
    public string? RunGroupId { get; init; }
}
