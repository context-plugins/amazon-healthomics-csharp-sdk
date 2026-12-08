namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the GetReferenceMetadata operation.
/// </summary>
public sealed record GetReferenceMetadataRequest
{
    /// <summary>
    /// The reference's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The reference's reference store ID.
    /// </summary>
    public required string ReferenceStoreId { get; init; }
}
