using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record DefinitionRepository
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connection to the source code repository.
    /// </summary>
    [JsonPropertyName("connectionArn")]
    public required string ConnectionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full repository identifier, including the repository owner and name. For example, 'repository-owner/repository-name'.
    /// </summary>
    [JsonPropertyName("fullRepositoryId")]
    public required string FullRepositoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceReference")]
    public SourceReference? SourceReference { get; init; }

    /// <summary>
    /// A list of file patterns to exclude when retrieving the workflow definition from the repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludeFilePatterns")]
    public IReadOnlyList<string>? ExcludeFilePatterns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DefinitionRepository? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionArn.ValueEquals(other.ConnectionArn)
            && FullRepositoryId.ValueEquals(other.FullRepositoryId)
            && SourceReference.ValueEquals(other.SourceReference)
            && ExcludeFilePatterns.ValueEquals(other.ExcludeFilePatterns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionArn);
        hash.AddValue(FullRepositoryId);
        hash.AddValue(SourceReference);
        hash.AddValue(ExcludeFilePatterns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
