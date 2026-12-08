using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record SequencestoreRequestUpdateSequenceStore
{
    /// <summary>
    /// A name for the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description for the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// To ensure that requests don't run multiple times, specify a unique token for each request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The S3 URI of a bucket and folder to store Read Sets that fail to upload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fallbackLocation")]
    public string? FallbackLocation { get; init; }

    /// <summary>
    /// The tags keys to propagate to the S3 objects associated with read sets in the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagatedSetLevelTags")]
    public IReadOnlyList<string>? PropagatedSetLevelTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3AccessConfig")]
    public S3AccessConfig? S3AccessConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SequencestoreRequestUpdateSequenceStore? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ClientToken.ValueEquals(other.ClientToken)
            && FallbackLocation.ValueEquals(other.FallbackLocation)
            && PropagatedSetLevelTags.ValueEquals(other.PropagatedSetLevelTags)
            && S3AccessConfig.ValueEquals(other.S3AccessConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ClientToken);
        hash.AddValue(FallbackLocation);
        hash.AddValue(PropagatedSetLevelTags);
        hash.AddValue(S3AccessConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
