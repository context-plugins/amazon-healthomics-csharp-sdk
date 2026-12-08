using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record SourceFiles
{
    /// <summary>
    /// The location of the first file in Amazon S3.
    /// </summary>
    [JsonPropertyName("source1")]
    public required string Source1
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The location of the second file in Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source2")]
    public string? Source2 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
