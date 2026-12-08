namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the DeleteReferenceStore operation.
/// </summary>
public sealed record DeleteReferenceStoreRequest
{
    /// <summary>
    /// The store's ID.
    /// </summary>
    public required string Id { get; init; }
}
