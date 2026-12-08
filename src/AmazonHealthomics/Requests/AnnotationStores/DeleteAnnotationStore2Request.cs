namespace AmazonHealthomics.Requests.AnnotationStores;

/// <summary>
/// The inputs of the DeleteAnnotationStore2 operation.
/// </summary>
public sealed record DeleteAnnotationStore2Request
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
