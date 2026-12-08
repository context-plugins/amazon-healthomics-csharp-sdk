using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record SequenceStoreS3Access
{
    /// <summary>
    /// The S3 URI of the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Uri")]
    public string? S3Uri { get; init; }

    /// <summary>
    /// This is ARN of the access point associated with the S3 bucket storing read sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3AccessPointArn")]
    public string? S3AccessPointArn { get; init; }

    /// <summary>
    /// Location of the access logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessLogLocation")]
    public string? AccessLogLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
