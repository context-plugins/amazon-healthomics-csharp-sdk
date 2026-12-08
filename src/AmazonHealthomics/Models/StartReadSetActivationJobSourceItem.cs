using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record StartReadSetActivationJobSourceItem
{
    /// <summary>
    /// The source's read set ID.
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
