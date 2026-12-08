using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record S3AccesspolicyRequest
{
    /// <summary>
    /// The resource policy that controls S3 access to the store.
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
