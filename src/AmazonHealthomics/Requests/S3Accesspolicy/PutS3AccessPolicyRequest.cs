using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.S3Accesspolicy;

/// <summary>
/// The inputs of the PutS3AccessPolicy operation.
/// </summary>
public sealed record PutS3AccessPolicyRequest
{
    /// <summary>
    /// The S3 access point ARN where you want to put the access policy.
    /// </summary>
    public required string S3AccessPointArn { get; init; }

    public S3AccesspolicyRequest? Body { get; init; }
}
