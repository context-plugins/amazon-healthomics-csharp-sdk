using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.AnnotationStore;

/// <summary>
/// The inputs of the UpdateAnnotationStore operation.
/// </summary>
public sealed record UpdateAnnotationStoreRequest
{
    /// <summary>
    /// A name for the store.
    /// </summary>
    public required string Name { get; init; }

    public AnnotationStoreRequestUpdateAnnotationStore? Body { get; init; }
}
