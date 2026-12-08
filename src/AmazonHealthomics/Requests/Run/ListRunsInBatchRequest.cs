namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the ListRunsInBatch operation.
/// </summary>
public sealed record ListRunsInBatchRequest
{
    /// <summary>
    /// The identifier portion of the run batch ARN.
    /// </summary>
    public required string BatchId { get; init; }

    /// <summary>
    /// The maximum number of runs to return.
    /// </summary>
    public int? MaxItems { get; init; }

    /// <summary>
    /// A pagination token returned from a prior ListRunsInBatch call.
    /// </summary>
    public string? StartingToken { get; init; }

    /// <summary>
    /// Filter runs by submission status.
    /// </summary>
    public string? SubmissionStatus { get; init; }

    /// <summary>
    /// Filter runs by the customer-provided run setting ID.
    /// </summary>
    public string? RunSettingId { get; init; }

    /// <summary>
    /// Filter runs by the HealthOmics-generated run ID.
    /// </summary>
    public string? RunId { get; init; }
}
