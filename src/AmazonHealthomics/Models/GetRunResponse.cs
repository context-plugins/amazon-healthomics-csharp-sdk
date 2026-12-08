using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record GetRunResponse
{
    /// <summary>
    /// The run's ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The run's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The run cache associated with the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheId")]
    public string? CacheId { get; init; }

    /// <summary>
    /// The run cache behavior for the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheBehavior")]
    public string? CacheBehavior { get; init; }

    /// <summary>
    /// The actual Nextflow engine version that Amazon Web Services HealthOmics used for the run. The other workflow definition languages don't provide a value for this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The run's status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The run's workflow ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowId")]
    public string? WorkflowId { get; init; }

    /// <summary>
    /// The run's workflow type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowType")]
    public string? WorkflowType { get; init; }

    /// <summary>
    /// The run's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runId")]
    public string? RunId { get; init; }

    /// <summary>
    /// The run's service role ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The run's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The run's group ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runGroupId")]
    public string? RunGroupId { get; init; }

    /// <summary>
    /// The run's batch ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("batchId")]
    public string? BatchId { get; init; }

    /// <summary>
    /// The run's priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// The run's definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definition")]
    public string? Definition { get; init; }

    /// <summary>
    /// The run's digest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("digest")]
    public string? Digest { get; init; }

    /// <summary>
    /// The run's parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The run's storage capacity in gibibytes. For dynamic storage, after the run has completed, this value is the maximum amount of storage used during the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageCapacity")]
    public int? StorageCapacity { get; init; }

    /// <summary>
    /// The run's output URI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputUri")]
    public string? OutputUri { get; init; }

    /// <summary>
    /// The run's log level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logLevel")]
    public string? LogLevel { get; init; }

    /// <summary>
    /// The run's resource digests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceDigests")]
    public IReadOnlyDictionary<string, string>? ResourceDigests
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Who started the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedBy")]
    public string? StartedBy { get; init; }

    /// <summary>
    /// When the run was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// When the run started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The run's stop time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopTime")]
    public DateTimeOffset? StopTime { get; init; }

    /// <summary>
    /// The run's status message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The run's tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The computational accelerator used to run the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accelerators")]
    public string? Accelerators { get; init; }

    /// <summary>
    /// The run's retention mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionMode")]
    public string? RetentionMode { get; init; }

    /// <summary>
    /// The reason a run has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logLocation")]
    public RunLogLocation? LogLocation { get; init; }

    /// <summary>
    /// The universally unique identifier for a run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    /// <summary>
    /// The destination for workflow outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runOutputUri")]
    public string? RunOutputUri { get; init; }

    /// <summary>
    /// The run's storage type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The ID of the workflow owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowOwnerId")]
    public string? WorkflowOwnerId { get; init; }

    /// <summary>
    /// The workflow version name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowVersionName")]
    public string? WorkflowVersionName { get; init; }

    /// <summary>
    /// The universally unique identifier (UUID) value for the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowUuid")]
    public string? WorkflowUuid { get; init; }

    /// <summary>
    /// Configuration for run networking behavior. If absent, this will default to RESTRICTED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkingMode")]
    public string? NetworkingMode { get; init; }

    /// <summary>
    /// Optional configuration for enabling scratch ephemeral storage mounted at /tmp. If absent, this will default to SHARED. This configuration is applicable only for CPU tasks. For tasks using GPUs, scratch storage is always LOCAL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scratchStorageMode")]
    public string? ScratchStorageMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public ConfigurationDetails? Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfig")]
    public VpcConfigResponse? VpcConfig { get; init; }

    /// <summary>
    /// The engine-specific settings for the workflow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engineSettings")]
    public IReadOnlyDictionary<string, JsonElement>? EngineSettings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Inline policy json for scoping down permissions via a session policy on the IAM role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionPolicy")]
    public string? SessionPolicy { get; init; }

    /// <summary>
    /// The service returns the value that the StartRun request specified for outputUriPrefixMode. The service returns SERVICE_DEFINED if the request did not specify a value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputUriPrefixMode")]
    public string? OutputUriPrefixMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRunResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && CacheId.ValueEquals(other.CacheId)
            && CacheBehavior.ValueEquals(other.CacheBehavior)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && Status.ValueEquals(other.Status)
            && WorkflowId.ValueEquals(other.WorkflowId)
            && WorkflowType.ValueEquals(other.WorkflowType)
            && RunId.ValueEquals(other.RunId)
            && RoleArn.ValueEquals(other.RoleArn)
            && Name.ValueEquals(other.Name)
            && RunGroupId.ValueEquals(other.RunGroupId)
            && BatchId.ValueEquals(other.BatchId)
            && Priority.ValueEquals(other.Priority)
            && Definition.ValueEquals(other.Definition)
            && Digest.ValueEquals(other.Digest)
            && Parameters.ValueEquals(other.Parameters)
            && StorageCapacity.ValueEquals(other.StorageCapacity)
            && OutputUri.ValueEquals(other.OutputUri)
            && LogLevel.ValueEquals(other.LogLevel)
            && ResourceDigests.ValueEquals(other.ResourceDigests)
            && StartedBy.ValueEquals(other.StartedBy)
            && CreationTime.ValueEquals(other.CreationTime)
            && StartTime.ValueEquals(other.StartTime)
            && StopTime.ValueEquals(other.StopTime)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && Tags.ValueEquals(other.Tags)
            && Accelerators.ValueEquals(other.Accelerators)
            && RetentionMode.ValueEquals(other.RetentionMode)
            && FailureReason.ValueEquals(other.FailureReason)
            && LogLocation.ValueEquals(other.LogLocation)
            && Uuid.ValueEquals(other.Uuid)
            && RunOutputUri.ValueEquals(other.RunOutputUri)
            && StorageType.ValueEquals(other.StorageType)
            && WorkflowOwnerId.ValueEquals(other.WorkflowOwnerId)
            && WorkflowVersionName.ValueEquals(other.WorkflowVersionName)
            && WorkflowUuid.ValueEquals(other.WorkflowUuid)
            && NetworkingMode.ValueEquals(other.NetworkingMode)
            && ScratchStorageMode.ValueEquals(other.ScratchStorageMode)
            && Configuration.ValueEquals(other.Configuration)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && EngineSettings.ValueEquals(other.EngineSettings)
            && SessionPolicy.ValueEquals(other.SessionPolicy)
            && OutputUriPrefixMode.ValueEquals(other.OutputUriPrefixMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(CacheId);
        hash.AddValue(CacheBehavior);
        hash.AddValue(EngineVersion);
        hash.AddValue(Status);
        hash.AddValue(WorkflowId);
        hash.AddValue(WorkflowType);
        hash.AddValue(RunId);
        hash.AddValue(RoleArn);
        hash.AddValue(Name);
        hash.AddValue(RunGroupId);
        hash.AddValue(BatchId);
        hash.AddValue(Priority);
        hash.AddValue(Definition);
        hash.AddValue(Digest);
        hash.AddValue(Parameters);
        hash.AddValue(StorageCapacity);
        hash.AddValue(OutputUri);
        hash.AddValue(LogLevel);
        hash.AddValue(ResourceDigests);
        hash.AddValue(StartedBy);
        hash.AddValue(CreationTime);
        hash.AddValue(StartTime);
        hash.AddValue(StopTime);
        hash.AddValue(StatusMessage);
        hash.AddValue(Tags);
        hash.AddValue(Accelerators);
        hash.AddValue(RetentionMode);
        hash.AddValue(FailureReason);
        hash.AddValue(LogLocation);
        hash.AddValue(Uuid);
        hash.AddValue(RunOutputUri);
        hash.AddValue(StorageType);
        hash.AddValue(WorkflowOwnerId);
        hash.AddValue(WorkflowVersionName);
        hash.AddValue(WorkflowUuid);
        hash.AddValue(NetworkingMode);
        hash.AddValue(ScratchStorageMode);
        hash.AddValue(Configuration);
        hash.AddValue(VpcConfig);
        hash.AddValue(EngineSettings);
        hash.AddValue(SessionPolicy);
        hash.AddValue(OutputUriPrefixMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
