namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the GetReference operation.
/// </summary>
public sealed record GetReferenceRequest
{
    /// <summary>
    /// The reference's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The reference's store ID.
    /// </summary>
    public required string ReferenceStoreId { get; init; }

    /// <summary>
    /// The part number to retrieve.
    /// </summary>
    public required int PartNumber { get; init; }

    /// <summary>
    /// The file to retrieve.
    /// </summary>
    public string? File { get; init; }

    /// <summary>
    /// The range to retrieve.
    /// </summary>
    public string? Range { get; init; }
}
