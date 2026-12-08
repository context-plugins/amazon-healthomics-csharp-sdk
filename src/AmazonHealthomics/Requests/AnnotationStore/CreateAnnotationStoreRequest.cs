using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.AnnotationStore;

/// <summary>
/// The inputs of the CreateAnnotationStore operation.
/// </summary>
public sealed record CreateAnnotationStoreRequest
{
    public AnnotationStoreRequest? Body { get; init; }
}
