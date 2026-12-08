using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record MultipartReadSetUploadListItem
{
    /// <summary>
    /// The sequence store ID used for the multipart upload.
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
    /// The type of file the read set originated from.
    /// </summary>
    [JsonPropertyName("sourceFileType")]
    public required string SourceFileType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The read set source's subject ID.
    /// </summary>
    [JsonPropertyName("subjectId")]
    public required string SubjectId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The read set source's sample ID.
    /// </summary>
    [JsonPropertyName("sampleId")]
    public required string SampleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source of an uploaded part.
    /// </summary>
    [JsonPropertyName("generatedFrom")]
    public required string GeneratedFrom
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source's reference ARN.
    /// </summary>
    [JsonPropertyName("referenceArn")]
    public required string ReferenceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of a read set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of a read set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Any tags you wish to add to a read set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The time stamp for when a direct upload was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required string CreationTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MultipartReadSetUploadListItem? other)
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
