using System.Collections.Generic;

namespace AmazonHealthomics.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The resource's ARN.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// Keys of tags to remove.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
