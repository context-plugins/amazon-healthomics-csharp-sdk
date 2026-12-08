namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the GetAnnotationImportJob operation.
/// </summary>
public sealed record GetAnnotationImportJobRequest
{
    /// <summary>
    /// The job's ID.
    /// </summary>
    public required string JobId { get; init; }
}
