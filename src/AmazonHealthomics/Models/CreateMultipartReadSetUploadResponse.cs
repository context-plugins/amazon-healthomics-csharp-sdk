using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record CreateMultipartReadSetUploadResponse
{
    /// <summary>
    /// The sequence store ID for the store that the read set will be created in.
    /// </summary>
    [JsonPropertyName("sequenceStoreId")]
    public required string SequenceStoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID for the initiated multipart upload.
    /// </summary>
    [JsonPropertyName("uploadId")]
    public required string UploadId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file type of the read set source.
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
    /// The source of the read set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedFrom")]
    public string? GeneratedFrom { get; init; }

    /// <summary>
    /// The read set source's reference ARN.
    /// </summary>
    [JsonPropertyName("referenceArn")]
    public required string ReferenceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the read set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the read set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags to add to the read set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The creation time of the multipart upload.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required string CreationTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateMultipartReadSetUploadResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SequenceStoreId.ValueEquals(other.SequenceStoreId)
            && UploadId.ValueEquals(other.UploadId)
            && SourceFileType.ValueEquals(other.SourceFileType)
            && SubjectId.ValueEquals(other.SubjectId)
            && SampleId.ValueEquals(other.SampleId)
            && GeneratedFrom.ValueEquals(other.GeneratedFrom)
            && ReferenceArn.ValueEquals(other.ReferenceArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && CreationTime.ValueEquals(other.CreationTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SequenceStoreId);
        hash.AddValue(UploadId);
        hash.AddValue(SourceFileType);
        hash.AddValue(SubjectId);
        hash.AddValue(SampleId);
        hash.AddValue(GeneratedFrom);
        hash.AddValue(ReferenceArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(CreationTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
