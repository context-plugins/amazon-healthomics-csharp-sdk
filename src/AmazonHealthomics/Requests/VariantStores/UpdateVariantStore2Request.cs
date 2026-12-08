using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VariantStores;

/// <summary>
/// The inputs of the UpdateVariantStore2 operation.
/// </summary>
public sealed record UpdateVariantStore2Request
{
    /// <summary>
    /// A name for the store.
    /// </summary>
    public required string Name { get; init; }

    public VariantStoreRequestUpdateVariantStore? Body { get; init; }
}
