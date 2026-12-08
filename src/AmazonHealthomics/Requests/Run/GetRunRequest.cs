using System.Collections.Generic;

namespace AmazonHealthomics.Requests.Run;

/// <summary>
/// The inputs of the GetRun operation.
/// </summary>
public sealed record GetRunRequest
{
    /// <summary>
    /// The run's ID.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The run's export format.
    /// </summary>
    public IReadOnlyList<string>? Export { get; init; }
}
