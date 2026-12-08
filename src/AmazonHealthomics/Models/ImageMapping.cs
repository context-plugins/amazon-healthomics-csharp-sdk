using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record ImageMapping
{
    /// <summary>
    /// Specifies the URI of the source image in the upstream registry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceImage")]
    public string? SourceImage { get; init; }

    /// <summary>
    /// Specifies the URI of the corresponding image in the private ECR registry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationImage")]
    public string? DestinationImage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
