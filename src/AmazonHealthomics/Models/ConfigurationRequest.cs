using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record ConfigurationRequest
{
    /// <summary>
    /// User-friendly name for the configuration.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional description for the configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("runConfigurations")]
    public required RunConfigurations RunConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional tags for the configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Optional request idempotency token. If not specified, a universally unique identifier (UUID) will be automatically generated for the request.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && RunConfigurations.ValueEquals(other.RunConfigurations)
            && Tags.ValueEquals(other.Tags)
            && RequestId.ValueEquals(other.RequestId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(RunConfigurations);
        hash.AddValue(Tags);
        hash.AddValue(RequestId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
