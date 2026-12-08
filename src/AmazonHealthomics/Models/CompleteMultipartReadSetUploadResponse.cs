using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record CompleteMultipartReadSetUploadResponse
{
    /// <summary>
    /// The read set ID created for an uploaded read set.
    /// </summary>
    [JsonPropertyName("readSetId")]
    public required string ReadSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
