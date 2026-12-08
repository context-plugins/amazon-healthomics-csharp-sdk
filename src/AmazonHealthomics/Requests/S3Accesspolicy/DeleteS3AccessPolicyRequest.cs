namespace AmazonHealthomics.Requests.S3Accesspolicy;

/// <summary>
/// The inputs of the DeleteS3AccessPolicy operation.
/// </summary>
public sealed record DeleteS3AccessPolicyRequest
{
    /// <summary>
    /// The S3 access point ARN that has the access policy.
    /// </summary>
    public required string S3AccessPointArn { get; init; }
}
