using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record InlineSetting
{
    /// <summary>
    /// A customer-provided unique identifier for this run configuration within the batch. After submission, use ListRunsInBatch to map each runSettingId to the HealthOmics-generated runId.
    /// </summary>
    [JsonPropertyName("runSettingId")]
    public required string RunSettingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional user-friendly name for this run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Override the destination S3 URI for this run's outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputUri")]
    public string? OutputUri { get; init; }

    /// <summary>
    /// Override the priority for this run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// Per-run workflow parameters. Merged with defaultRunSetting.parameters; values in this object take precedence when keys overlap.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The expected Amazon Web Services account ID of the owner of the output S3 bucket for this run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputBucketOwnerId")]
    public string? OutputBucketOwnerId { get; init; }

    /// <summary>
    /// Per-run Amazon Web Services tags. Merged with defaultRunSetting.runTags; values in this object take precedence when keys overlap.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runTags")]
    public IReadOnlyDictionary<string, string>? RunTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Per-run engine-specific settings. Use this field to specify configuration options that are specific to the workflow engine (for example, Nextflow profiles). Overrides defaultRunSetting.engineSettings for this run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engineSettings")]
    public IReadOnlyDictionary<string, JsonElement>? EngineSettings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlineSetting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RunSettingId.ValueEquals(other.RunSettingId)
            && Name.ValueEquals(other.Name)
            && OutputUri.ValueEquals(other.OutputUri)
            && Priority.ValueEquals(other.Priority)
            && Parameters.ValueEquals(other.Parameters)
            && OutputBucketOwnerId.ValueEquals(other.OutputBucketOwnerId)
            && RunTags.ValueEquals(other.RunTags)
            && EngineSettings.ValueEquals(other.EngineSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RunSettingId);
        hash.AddValue(Name);
        hash.AddValue(OutputUri);
        hash.AddValue(Priority);
        hash.AddValue(Parameters);
        hash.AddValue(OutputBucketOwnerId);
        hash.AddValue(RunTags);
        hash.AddValue(EngineSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
