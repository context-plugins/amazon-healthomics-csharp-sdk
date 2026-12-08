using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record TsvVersionOptions
{
    /// <summary>
    /// The store version's annotation type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annotationType")]
    public string? AnnotationType { get; init; }

    /// <summary>
    /// The annotation store version's header key to column name mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formatToHeader")]
    public IReadOnlyDictionary<string, string>? FormatToHeader
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The TSV schema for an annotation store version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public IReadOnlyList<string>? Schema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TsvVersionOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnnotationType.ValueEquals(other.AnnotationType)
            && FormatToHeader.ValueEquals(other.FormatToHeader)
            && Schema.ValueEquals(other.Schema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnnotationType);
        hash.AddValue(FormatToHeader);
        hash.AddValue(Schema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
