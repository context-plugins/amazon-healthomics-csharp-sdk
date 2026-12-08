namespace AmazonHealthomics.Requests.Share;

/// <summary>
/// The inputs of the GetShare operation.
/// </summary>
public sealed record GetShareRequest
{
    /// <summary>
    /// The ID of the share.
    /// </summary>
    public required string ShareId { get; init; }
}
