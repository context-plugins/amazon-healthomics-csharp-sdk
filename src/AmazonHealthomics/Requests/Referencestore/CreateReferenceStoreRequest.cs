using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the CreateReferenceStore operation.
/// </summary>
public sealed record CreateReferenceStoreRequest
{
    public ReferencestoreRequest? Body { get; init; }
}
