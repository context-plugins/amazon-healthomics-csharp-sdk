using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.AnnotationStores;

/// <summary>
/// The inputs of the UpdateAnnotationStore2 operation.
/// </summary>
public sealed record UpdateAnnotationStore2Request
{
    /// <summary>
    /// A name for the store.
    /// </summary>
    public required string Name { get; init; }

    public AnnotationStoreRequestUpdateAnnotationStore? Body { get; init; }
}
