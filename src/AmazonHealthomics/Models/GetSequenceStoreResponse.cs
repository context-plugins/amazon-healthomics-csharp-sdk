using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record GetSequenceStoreResponse
{
    /// <summary>
    /// The store's ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The store's ARN.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The store's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The store's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sseConfig")]
    public SseConfig? SseConfig { get; init; }

    /// <summary>
    /// When the store was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required string CreationTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An S3 location that is used to store files that have failed a direct upload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fallbackLocation")]
    public string? FallbackLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Access")]
    public SequenceStoreS3Access? S3Access { get; init; }

    /// <summary>
    /// The algorithm family of the ETag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eTagAlgorithmFamily")]
    public string? ETagAlgorithmFamily { get; init; }

    /// <summary>
    /// The status of the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The status message of the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The tags keys to propagate to the S3 objects associated with read sets in the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagatedSetLevelTags")]
    public IReadOnlyList<string>? PropagatedSetLevelTags { get; init; }

    /// <summary>
    /// The last-updated time of the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateTime")]
    public string? UpdateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSequenceStoreResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SseConfig.ValueEquals(other.SseConfig)
            && CreationTime.ValueEquals(other.CreationTime)
            && FallbackLocation.ValueEquals(other.FallbackLocation)
            && S3Access.ValueEquals(other.S3Access)
            && ETagAlgorithmFamily.ValueEquals(other.ETagAlgorithmFamily)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && PropagatedSetLevelTags.ValueEquals(other.PropagatedSetLevelTags)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SseConfig);
        hash.AddValue(CreationTime);
        hash.AddValue(FallbackLocation);
        hash.AddValue(S3Access);
        hash.AddValue(ETagAlgorithmFamily);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(PropagatedSetLevelTags);
        hash.AddValue(UpdateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
