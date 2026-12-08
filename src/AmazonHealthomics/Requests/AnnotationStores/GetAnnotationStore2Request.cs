namespace AmazonHealthomics.Requests.AnnotationStores;

/// <summary>
/// The inputs of the GetAnnotationStore2 operation.
/// </summary>
public sealed record GetAnnotationStore2Request
{
    /// <summary>
    /// The store's name.
    /// </summary>
    public required string Name { get; init; }
}
