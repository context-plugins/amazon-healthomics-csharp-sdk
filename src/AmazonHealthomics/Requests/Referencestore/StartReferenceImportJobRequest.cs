using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the StartReferenceImportJob operation.
/// </summary>
public sealed record StartReferenceImportJobRequest
{
    /// <summary>
    /// The job's reference store ID.
    /// </summary>
    public required string ReferenceStoreId { get; init; }

    public ReferencestoreImportjobRequest? Body { get; init; }
}
