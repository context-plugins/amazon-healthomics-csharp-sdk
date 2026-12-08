using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the StartAnnotationImportJob operation.
/// </summary>
public sealed record StartAnnotationImportJobRequest
{
    public ImportAnnotationRequest? Body { get; init; }
}
