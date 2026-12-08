using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record StartReadSetImportJobSourceItem
{
    [JsonPropertyName("sourceFiles")]
    public required SourceFiles SourceFiles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source's file type.
    /// </summary>
    [JsonPropertyName("sourceFileType")]
    public required string SourceFileType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source's subject ID.
    /// </summary>
    [JsonPropertyName("subjectId")]
    public required string SubjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source's sample ID.
    /// </summary>
    [JsonPropertyName("sampleId")]
    public required string SampleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Where the source originated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedFrom")]
    public string? GeneratedFrom { get; init; }

    /// <summary>
    /// The source's reference ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceArn")]
    public string? ReferenceArn { get; init; }

    /// <summary>
    /// The source's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The source's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The source's tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartReadSetImportJobSourceItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceFiles.ValueEquals(other.SourceFiles)
            && SourceFileType.ValueEquals(other.SourceFileType)
            && SubjectId.ValueEquals(other.SubjectId)
            && SampleId.ValueEquals(other.SampleId)
            && GeneratedFrom.ValueEquals(other.GeneratedFrom)
            && ReferenceArn.ValueEquals(other.ReferenceArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceFiles);
        hash.AddValue(SourceFileType);
        hash.AddValue(SubjectId);
        hash.AddValue(SampleId);
        hash.AddValue(GeneratedFrom);
        hash.AddValue(ReferenceArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
