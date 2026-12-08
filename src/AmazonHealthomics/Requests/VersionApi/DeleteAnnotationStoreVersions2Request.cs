using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.VersionApi;

/// <summary>
/// The inputs of the DeleteAnnotationStoreVersions2 operation.
/// </summary>
public sealed record DeleteAnnotationStoreVersions2Request
{
    /// <summary>
    /// The name of the annotation store from which versions are being deleted.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Forces the deletion of an annotation store version when imports are in-progress..
    /// </summary>
    public string? Force { get; init; }

    public AnnotationStoreVersionsDeleteRequest? Body { get; init; }
}
