using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record UpdateSequenceStoreResponse
{
    /// <summary>
    /// The ID of the sequence store.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the sequence store.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Description of the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sseConfig")]
    public SseConfig? SseConfig { get; init; }

    /// <summary>
    /// The time when the store was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required string CreationTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The last-updated time of the Sequence Store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateTime")]
    public string? UpdateTime { get; init; }

    /// <summary>
    /// The tags keys to propagate to the S3 objects associated with read sets in the sequence store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagatedSetLevelTags")]
    public IReadOnlyList<string>? PropagatedSetLevelTags { get; init; }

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
    /// The S3 URI of a bucket and folder to store Read Sets that fail to upload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fallbackLocation")]
    public string? FallbackLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Access")]
    public SequenceStoreS3Access? S3Access { get; init; }

    /// <summary>
    /// The ETag algorithm family to use on ingested read sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eTagAlgorithmFamily")]
    public string? ETagAlgorithmFamily { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateSequenceStoreResponse? other)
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
            && UpdateTime.ValueEquals(other.UpdateTime)
            && PropagatedSetLevelTags.ValueEquals(other.PropagatedSetLevelTags)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && FallbackLocation.ValueEquals(other.FallbackLocation)
            && S3Access.ValueEquals(other.S3Access)
            && ETagAlgorithmFamily.ValueEquals(other.ETagAlgorithmFamily)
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
        hash.AddValue(UpdateTime);
        hash.AddValue(PropagatedSetLevelTags);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(FallbackLocation);
        hash.AddValue(S3Access);
        hash.AddValue(ETagAlgorithmFamily);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
