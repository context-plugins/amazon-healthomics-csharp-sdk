using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record RunGroupRequest
{
    /// <summary>
    /// A name for the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The maximum number of CPUs that can run concurrently across all active runs in the run group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxCpus")]
    public int? MaxCpus { get; init; }

    /// <summary>
    /// The maximum number of runs that can be running at the same time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxRuns")]
    public int? MaxRuns { get; init; }

    /// <summary>
    /// The maximum time for each run (in minutes). If a run exceeds the maximum run time, the run fails automatically.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxDuration")]
    public int? MaxDuration { get; init; }

    /// <summary>
    /// Tags for the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// To ensure that requests don't run multiple times, specify a unique ID for each request.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of GPUs that can run concurrently across all active runs in the run group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxGpus")]
    public int? MaxGpus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && MaxCpus.ValueEquals(other.MaxCpus)
            && MaxRuns.ValueEquals(other.MaxRuns)
            && MaxDuration.ValueEquals(other.MaxDuration)
            && Tags.ValueEquals(other.Tags)
            && RequestId.ValueEquals(other.RequestId)
            && MaxGpus.ValueEquals(other.MaxGpus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(MaxCpus);
        hash.AddValue(MaxRuns);
        hash.AddValue(MaxDuration);
        hash.AddValue(Tags);
        hash.AddValue(RequestId);
        hash.AddValue(MaxGpus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
