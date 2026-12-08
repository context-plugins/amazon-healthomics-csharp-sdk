namespace AmazonHealthomics.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The resource's ARN.
    /// </summary>
    public required string ResourceArn { get; init; }
}
