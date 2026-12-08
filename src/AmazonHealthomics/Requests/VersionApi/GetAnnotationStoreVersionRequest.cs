namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the GetAnnotationStoreVersion operation.
/// </summary>
public sealed record GetAnnotationStoreVersionRequest
{
    /// <summary>
    /// The name given to an annotation store version to distinguish it from others.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The name given to an annotation store version to distinguish it from others.
    /// </summary>
    public required string VersionName { get; init; }
}
