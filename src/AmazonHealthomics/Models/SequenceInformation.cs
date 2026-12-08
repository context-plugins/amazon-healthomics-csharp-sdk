using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record SequenceInformation
{
    /// <summary>
    /// The sequence's total read count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalReadCount")]
    public int? TotalReadCount { get; init; }

    /// <summary>
    /// The sequence's total base count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalBaseCount")]
    public int? TotalBaseCount { get; init; }

    /// <summary>
    /// Where the sequence originated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedFrom")]
    public string? GeneratedFrom { get; init; }

    /// <summary>
    /// The sequence's alignment setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alignment")]
    public string? Alignment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
