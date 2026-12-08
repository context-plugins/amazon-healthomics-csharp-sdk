namespace AmazonHealthomics.Requests.VariantStores;

/// <summary>
/// The inputs of the DeleteVariantStore2 operation.
/// </summary>
public sealed record DeleteVariantStore2Request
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
