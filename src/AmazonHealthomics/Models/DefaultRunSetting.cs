using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record DefaultRunSetting
{
    /// <summary>
    /// The identifier of the workflow to run.
    /// </summary>
    [JsonPropertyName("workflowId")]
    public required string WorkflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the originating workflow. Batch runs are not supported with READY2RUN workflows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowType")]
    public string? WorkflowType { get; init; }

    /// <summary>
    /// The IAM role ARN that grants HealthOmics permissions to access required Amazon Web Services resources such as Amazon S3 and CloudWatch. The role must have the same permissions required for individual StartRun calls.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional user-friendly name applied to each workflow run. Can be overridden per run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The identifier of the run cache to associate with the runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheId")]
    public string? CacheId { get; init; }

    /// <summary>
    /// The cache behavior for the runs. Requires cacheId to be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheBehavior")]
    public string? CacheBehavior { get; init; }

    /// <summary>
    /// The ID of the run group to contain all workflow runs in the batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runGroupId")]
    public string? RunGroupId { get; init; }

    /// <summary>
    /// An integer priority for the workflow runs. Higher values correspond to higher priority. A value of 0 corresponds to the lowest priority. Can be overridden per run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// Workflow parameter names and values shared across all runs. Merged with per-run parameters; run-specific values take precedence when keys overlap. Can be overridden per run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The filesystem size in gibibytes (GiB) provisioned for each workflow run and shared by all tasks in that run. Defaults to 1200 GiB if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageCapacity")]
    public int? StorageCapacity { get; init; }

    /// <summary>
    /// The destination S3 URI for workflow outputs. Must begin with s3://. The roleArn must grant write permissions to this bucket. Can be overridden per run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputUri")]
    public string? OutputUri { get; init; }

    /// <summary>
    /// The verbosity level for CloudWatch Logs emitted during each run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logLevel")]
    public string? LogLevel { get; init; }

    /// <summary>
    /// Amazon Web Services tags to associate with each workflow run. Merged with per-run runTags; run-specific values take precedence when keys overlap.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runTags")]
    public IReadOnlyDictionary<string, string>? RunTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The retention behavior for runs after completion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionMode")]
    public string? RetentionMode { get; init; }

    /// <summary>
    /// The storage type for the workflow runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the workflow owner, used for cross-account workflow sharing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowOwnerId")]
    public string? WorkflowOwnerId { get; init; }

    /// <summary>
    /// The expected Amazon Web Services account ID of the owner of the output S3 bucket. Can be overridden per run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputBucketOwnerId")]
    public string? OutputBucketOwnerId { get; init; }

    /// <summary>
    /// The version name of the specified workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowVersionName")]
    public string? WorkflowVersionName { get; init; }

    /// <summary>
    /// Optional configuration for run networking behavior. If not specified, this will default to RESTRICTED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkingMode")]
    public string? NetworkingMode { get; init; }

    /// <summary>
    /// Optional configuration name to use for the workflow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationName")]
    public string? ConfigurationName { get; init; }

    /// <summary>
    /// Optional inline policy json for scoping down permissions via a session policy on the IAM role provided in the roleArn parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionPolicy")]
    public string? SessionPolicy { get; init; }

    /// <summary>
    /// Engine-specific settings for the workflow run. Use this field to specify configuration options that are specific to the workflow engine (for example, Nextflow profiles).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engineSettings")]
    public IReadOnlyDictionary<string, JsonElement>? EngineSettings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Optional configuration for enabling scratch ephemeral storage mounted at /tmp. If not specified, this will default to SHARED. This configuration is applicable only for CPU tasks. For tasks using GPUs, scratch storage is always LOCAL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scratchStorageMode")]
    public string? ScratchStorageMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DefaultRunSetting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkflowId.ValueEquals(other.WorkflowId)
            && WorkflowType.ValueEquals(other.WorkflowType)
            && RoleArn.ValueEquals(other.RoleArn)
            && Name.ValueEquals(other.Name)
            && CacheId.ValueEquals(other.CacheId)
            && CacheBehavior.ValueEquals(other.CacheBehavior)
            && RunGroupId.ValueEquals(other.RunGroupId)
            && Priority.ValueEquals(other.Priority)
            && Parameters.ValueEquals(other.Parameters)
            && StorageCapacity.ValueEquals(other.StorageCapacity)
            && OutputUri.ValueEquals(other.OutputUri)
            && LogLevel.ValueEquals(other.LogLevel)
            && RunTags.ValueEquals(other.RunTags)
            && RetentionMode.ValueEquals(other.RetentionMode)
            && StorageType.ValueEquals(other.StorageType)
            && WorkflowOwnerId.ValueEquals(other.WorkflowOwnerId)
            && OutputBucketOwnerId.ValueEquals(other.OutputBucketOwnerId)
            && WorkflowVersionName.ValueEquals(other.WorkflowVersionName)
            && NetworkingMode.ValueEquals(other.NetworkingMode)
            && ConfigurationName.ValueEquals(other.ConfigurationName)
            && SessionPolicy.ValueEquals(other.SessionPolicy)
            && EngineSettings.ValueEquals(other.EngineSettings)
            && ScratchStorageMode.ValueEquals(other.ScratchStorageMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkflowId);
        hash.AddValue(WorkflowType);
        hash.AddValue(RoleArn);
        hash.AddValue(Name);
        hash.AddValue(CacheId);
        hash.AddValue(CacheBehavior);
        hash.AddValue(RunGroupId);
        hash.AddValue(Priority);
        hash.AddValue(Parameters);
        hash.AddValue(StorageCapacity);
        hash.AddValue(OutputUri);
        hash.AddValue(LogLevel);
        hash.AddValue(RunTags);
        hash.AddValue(RetentionMode);
        hash.AddValue(StorageType);
        hash.AddValue(WorkflowOwnerId);
        hash.AddValue(OutputBucketOwnerId);
        hash.AddValue(WorkflowVersionName);
        hash.AddValue(NetworkingMode);
        hash.AddValue(ConfigurationName);
        hash.AddValue(SessionPolicy);
        hash.AddValue(EngineSettings);
        hash.AddValue(ScratchStorageMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
