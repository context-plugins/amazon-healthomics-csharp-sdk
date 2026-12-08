using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;
using AmazonHealthomics.Models.Enums;

namespace AmazonHealthomics.Models;

public record PutS3AccessPolicyResponse
{
    /// <summary>
    /// The S3 access point ARN that now has the access policy.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
