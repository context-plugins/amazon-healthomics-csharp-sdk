namespace AmazonHealthomics.Requests.AnnotationStore;

/// <summary>
/// The inputs of the GetAnnotationStore operation.
/// </summary>
public sealed record GetAnnotationStoreRequest
{
    /// <summary>
    /// The store's name.
    /// </summary>
    public required string Name { get; init; }
}
