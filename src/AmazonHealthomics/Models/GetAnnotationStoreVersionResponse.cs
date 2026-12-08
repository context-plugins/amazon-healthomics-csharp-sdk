using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record GetAnnotationStoreVersionResponse
{
    /// <summary>
    /// The store ID for annotation store version.
    /// </summary>
    [JsonPropertyName("storeId")]
    public required string StoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The annotation store version ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of an annotation store version.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Arn for the annotation store.
    /// </summary>
    [JsonPropertyName("versionArn")]
    public required string VersionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the annotation store.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name given to an annotation store version to distinguish it from others.
    /// </summary>
    [JsonPropertyName("versionName")]
    public required string VersionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for an annotation store version.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time stamp for when an annotation store version was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The time stamp for when an annotation store version was updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required DateTimeOffset UpdateTime { get; init; }

    /// <summary>
    /// Any tags associated with an annotation store version.
    /// </summary>
    [JsonPropertyName("tags")]
    public required IReadOnlyDictionary<string, string> Tags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionOptions")]
    public VersionOptions? VersionOptions { get; init; }

    /// <summary>
    /// The status of an annotation store version.
    /// </summary>
    [JsonPropertyName("statusMessage")]
    public required string StatusMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the annotation store version in Bytes.
    /// </summary>
    [JsonPropertyName("versionSizeBytes")]
    public required int VersionSizeBytes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAnnotationStoreVersionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StoreId.ValueEquals(other.StoreId)
            && Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && VersionArn.ValueEquals(other.VersionArn)
            && Name.ValueEquals(other.Name)
            && VersionName.ValueEquals(other.VersionName)
            && Description.ValueEquals(other.Description)
            && CreationTime.ValueEquals(other.CreationTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && Tags.ValueEquals(other.Tags)
            && VersionOptions.ValueEquals(other.VersionOptions)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && VersionSizeBytes.ValueEquals(other.VersionSizeBytes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StoreId);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(VersionArn);
        hash.AddValue(Name);
        hash.AddValue(VersionName);
        hash.AddValue(Description);
        hash.AddValue(CreationTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(Tags);
        hash.AddValue(VersionOptions);
        hash.AddValue(StatusMessage);
        hash.AddValue(VersionSizeBytes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
