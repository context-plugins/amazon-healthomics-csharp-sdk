using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the UpdateAnnotationStoreVersion operation.
/// </summary>
public sealed record UpdateAnnotationStoreVersionRequest
{
    /// <summary>
    /// The name of an annotation store.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The name of an annotation store version.
    /// </summary>
    public required string VersionName { get; init; }

    public AnnotationStoreVersionRequestUpdateAnnotationStoreVersion? Body { get; init; }
}
