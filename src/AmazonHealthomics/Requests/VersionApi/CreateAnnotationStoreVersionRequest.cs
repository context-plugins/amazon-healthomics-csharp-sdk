using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the CreateAnnotationStoreVersion operation.
/// </summary>
public sealed record CreateAnnotationStoreVersionRequest
{
    /// <summary>
    /// The name of an annotation store version from which versions are being created.
    /// </summary>
    public required string Name { get; init; }

    public AnnotationStoreVersionRequest? Body { get; init; }
}
