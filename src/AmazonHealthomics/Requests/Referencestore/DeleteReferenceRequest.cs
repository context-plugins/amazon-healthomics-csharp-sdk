namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the DeleteReference operation.
/// </summary>
public sealed record DeleteReferenceRequest
{
    /// <summary>
    /// The reference's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The reference's store ID.
    /// </summary>
    public required string ReferenceStoreId { get; init; }
}
