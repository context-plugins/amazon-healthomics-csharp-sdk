using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record RunBatchDeleteRequest
{
    /// <summary>
    /// The identifier portion of the run batch ARN.
    /// </summary>
    [JsonPropertyName("batchId")]
    public required string BatchId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
