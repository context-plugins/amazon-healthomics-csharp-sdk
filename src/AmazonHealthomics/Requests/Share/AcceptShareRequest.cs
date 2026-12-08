namespace AmazonHealthomics.Requests.Share;

/// <summary>
/// The inputs of the AcceptShare operation.
/// </summary>
public sealed record AcceptShareRequest
{
    /// <summary>
    /// The ID of the resource share.
    /// </summary>
    public required string ShareId { get; init; }
}
