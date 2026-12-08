namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the CancelAnnotationImportJob operation.
/// </summary>
public sealed record CancelAnnotationImportJobRequest
{
    /// <summary>
    /// The job's ID.
    /// </summary>
    public required string JobId { get; init; }
}
