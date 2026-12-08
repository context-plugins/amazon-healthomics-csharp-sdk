using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record RunCacheRequestUpdateRunCache
{
    /// <summary>
    /// Update the default run cache behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheBehavior")]
    public string? CacheBehavior { get; init; }

    /// <summary>
    /// Update the run cache description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Update the name of the run cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
