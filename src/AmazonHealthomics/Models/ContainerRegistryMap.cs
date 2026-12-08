using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record ContainerRegistryMap
{
    /// <summary>
    /// The mappings between upstream container registries and repository prefixes in your Amazon Elastic Container Registry (Amazon ECR) private registry. The list can include both pull through cache mappings and mappings for registries that Amazon Web Services HealthOmics copies images from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registryMappings")]
    public IReadOnlyList<RegistryMapping>? RegistryMappings { get; init; }

    /// <summary>
    /// Image mappings specify path mappings between the ECR private repository and their corresponding external repositories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageMappings")]
    public IReadOnlyList<ImageMapping>? ImageMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerRegistryMap? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegistryMappings.ValueEquals(other.RegistryMappings)
            && ImageMappings.ValueEquals(other.ImageMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegistryMappings);
        hash.AddValue(ImageMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
