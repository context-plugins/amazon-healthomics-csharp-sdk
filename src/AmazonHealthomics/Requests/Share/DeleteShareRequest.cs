namespace AmazonHealthomics.Requests.Share;

/// <summary>
/// The inputs of the DeleteShare operation.
/// </summary>
public sealed record DeleteShareRequest
{
    /// <summary>
    /// The ID for the resource share to be deleted.
    /// </summary>
    public required string ShareId { get; init; }
}
