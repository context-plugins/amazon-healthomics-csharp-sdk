using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the StartRun operation.
/// </summary>
public sealed record StartRunRequest
{
    public RunRequest? Body { get; init; }
}
