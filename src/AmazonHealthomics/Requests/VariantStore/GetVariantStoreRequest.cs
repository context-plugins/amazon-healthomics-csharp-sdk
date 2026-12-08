namespace AmazonHealthomics.Requests.VariantStore;

/// <summary>
/// The inputs of the GetVariantStore operation.
/// </summary>
public sealed record GetVariantStoreRequest
{
    /// <summary>
    /// The store's name.
    /// </summary>
    public required string Name { get; init; }
}
