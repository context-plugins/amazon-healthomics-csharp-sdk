namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the GetReferenceStore operation.
/// </summary>
public sealed record GetReferenceStoreRequest
{
    /// <summary>
    /// The store's ID.
    /// </summary>
    public required string Id { get; init; }
}
