namespace AmazonHealthomics.Requests.AnnotationStore;

/// <summary>
/// The inputs of the DeleteAnnotationStore operation.
/// </summary>
public sealed record DeleteAnnotationStoreRequest
{
    /// <summary>
    /// The store's name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Whether to force deletion.
    /// </summary>
    public string? Force { get; init; }
}
