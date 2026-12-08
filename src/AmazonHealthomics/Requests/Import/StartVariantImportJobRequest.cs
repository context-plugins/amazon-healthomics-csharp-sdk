using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the StartVariantImportJob operation.
/// </summary>
public sealed record StartVariantImportJobRequest
{
    public ImportVariantRequest? Body { get; init; }
}
