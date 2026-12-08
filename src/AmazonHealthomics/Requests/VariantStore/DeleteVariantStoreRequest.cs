namespace AmazonHealthomics.Requests.VariantStore;

/// <summary>
/// The inputs of the DeleteVariantStore operation.
/// </summary>
public sealed record DeleteVariantStoreRequest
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
