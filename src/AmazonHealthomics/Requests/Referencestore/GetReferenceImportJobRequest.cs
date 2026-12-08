namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the GetReferenceImportJob operation.
/// </summary>
public sealed record GetReferenceImportJobRequest
{
    /// <summary>
    /// The job's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The job's reference store ID.
    /// </summary>
    public required string ReferenceStoreId { get; init; }
}
