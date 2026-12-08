namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the CancelVariantImportJob operation.
/// </summary>
public sealed record CancelVariantImportJobRequest
{
    /// <summary>
    /// The job's ID.
    /// </summary>
    public required string JobId { get; init; }
}
