using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VariantStore;

/// <summary>
/// The inputs of the CreateVariantStore operation.
/// </summary>
public sealed record CreateVariantStoreRequest
{
    public VariantStoreRequest? Body { get; init; }
}
