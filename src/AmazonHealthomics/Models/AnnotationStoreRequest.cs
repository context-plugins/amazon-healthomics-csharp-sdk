using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record AnnotationStoreRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference")]
    public ReferenceItem? Reference { get; init; }

    /// <summary>
    /// A name for the store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description for the store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Tags for the store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The name given to an annotation store version to distinguish it from other versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionName")]
    public string? VersionName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sseConfig")]
    public SseConfig? SseConfig { get; init; }

    /// <summary>
    /// The annotation file format of the store.
    /// </summary>
    [JsonPropertyName("storeFormat")]
    public required string StoreFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeOptions")]
    public StoreOptions? StoreOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnnotationStoreRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Reference.ValueEquals(other.Reference)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && VersionName.ValueEquals(other.VersionName)
            && SseConfig.ValueEquals(other.SseConfig)
            && StoreFormat.ValueEquals(other.StoreFormat)
            && StoreOptions.ValueEquals(other.StoreOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Reference);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(VersionName);
        hash.AddValue(SseConfig);
        hash.AddValue(StoreFormat);
        hash.AddValue(StoreOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
