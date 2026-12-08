namespace AmazonHealthomics.Requests.VariantStores;

/// <summary>
/// The inputs of the GetVariantStore2 operation.
/// </summary>
public sealed record GetVariantStore2Request
{
    /// <summary>
    /// The store's name.
    /// </summary>
    public required string Name { get; init; }
}
