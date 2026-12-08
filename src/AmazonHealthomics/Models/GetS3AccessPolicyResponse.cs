using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;
using AmazonHealthomics.Models.Enums;

namespace AmazonHealthomics.Models;

public record GetS3AccessPolicyResponse
{
    /// <summary>
    /// The S3 access point ARN that has the access policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3AccessPointArn")]
    public string? S3AccessPointArn { get; init; }

    /// <summary>
    /// The Amazon Web Services-generated Sequence Store or Reference Store ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeId")]
    public string? StoreId { get; init; }

    /// <summary>
    /// The type of store associated with the access point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeType")]
    public StoreType? StoreType { get; init; }

    /// <summary>
    /// The time when the policy was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateTime")]
    public string? UpdateTime { get; init; }

    /// <summary>
    /// The current resource policy that controls S3 access on the store.
    /// </summary>
    [JsonPropertyName("s3AccessPolicy")]
    public required string S3AccessPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
