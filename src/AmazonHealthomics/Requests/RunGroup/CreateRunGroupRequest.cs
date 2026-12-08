using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.RunGroup;

/// <summary>
/// The inputs of the CreateRunGroup operation.
/// </summary>
public sealed record CreateRunGroupRequest
{
    public RunGroupRequest? Body { get; init; }
}
