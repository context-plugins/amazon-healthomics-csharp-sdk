using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Share;

/// <summary>
/// The inputs of the CreateShare operation.
/// </summary>
public sealed record CreateShareRequest
{
    public ShareRequest? Body { get; init; }
}
