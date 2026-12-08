using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.AnnotationStores;

/// <summary>
/// The inputs of the CreateAnnotationStore2 operation.
/// </summary>
public sealed record CreateAnnotationStore2Request
{
    public AnnotationStoreRequest? Body { get; init; }
}
