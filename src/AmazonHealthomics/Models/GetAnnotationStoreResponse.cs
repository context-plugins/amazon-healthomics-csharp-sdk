using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record GetAnnotationStoreResponse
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
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("reference")]
    public required ReferenceItem Reference
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The store's status.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The store's ARN.
    /// </summary>
    [JsonPropertyName("storeArn")]
    public required string StoreArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The store's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The store's description.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sseConfig")]
    public required SseConfig SseConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the store was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// When the store was updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required DateTimeOffset UpdateTime { get; init; }

    /// <summary>
    /// The store's tags.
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
    [JsonPropertyName("storeOptions")]
    public StoreOptions? StoreOptions { get; init; }

    /// <summary>
    /// The store's annotation file format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeFormat")]
    public string? StoreFormat { get; init; }

    /// <summary>
    /// A status message.
    /// </summary>
    [JsonPropertyName("statusMessage")]
    public required string StatusMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The store's size in bytes.
    /// </summary>
    [JsonPropertyName("storeSizeBytes")]
    public required int StoreSizeBytes { get; init; }

    /// <summary>
    /// An integer indicating how many versions of an annotation store exist.
    /// </summary>
    [JsonPropertyName("numVersions")]
    public required int NumVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAnnotationStoreResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Reference.ValueEquals(other.Reference)
            && Status.ValueEquals(other.Status)
            && StoreArn.ValueEquals(other.StoreArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SseConfig.ValueEquals(other.SseConfig)
            && CreationTime.ValueEquals(other.CreationTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && Tags.ValueEquals(other.Tags)
            && StoreOptions.ValueEquals(other.StoreOptions)
            && StoreFormat.ValueEquals(other.StoreFormat)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && StoreSizeBytes.ValueEquals(other.StoreSizeBytes)
            && NumVersions.ValueEquals(other.NumVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Reference);
        hash.AddValue(Status);
        hash.AddValue(StoreArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SseConfig);
        hash.AddValue(CreationTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(Tags);
        hash.AddValue(StoreOptions);
        hash.AddValue(StoreFormat);
        hash.AddValue(StatusMessage);
        hash.AddValue(StoreSizeBytes);
        hash.AddValue(NumVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
