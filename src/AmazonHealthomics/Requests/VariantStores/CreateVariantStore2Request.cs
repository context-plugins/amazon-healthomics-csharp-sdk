using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VariantStores;

/// <summary>
/// The inputs of the CreateVariantStore2 operation.
/// </summary>
public sealed record CreateVariantStore2Request
{
    public VariantStoreRequest? Body { get; init; }
}
