using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VariantStore;

/// <summary>
/// The inputs of the UpdateVariantStore operation.
/// </summary>
public sealed record UpdateVariantStoreRequest
{
    /// <summary>
    /// A name for the store.
    /// </summary>
    public required string Name { get; init; }

    public VariantStoreRequestUpdateVariantStore? Body { get; init; }
}
