namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the GetVariantImportJob operation.
/// </summary>
public sealed record GetVariantImportJobRequest
{
    /// <summary>
    /// The job's ID.
    /// </summary>
    public required string JobId { get; init; }
}
