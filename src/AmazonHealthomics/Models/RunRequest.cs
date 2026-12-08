using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record RunRequest
{
    /// <summary>
    /// The run's workflow ID. The workflowId is not the UUID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowId")]
    public string? WorkflowId { get; init; }

    /// <summary>
    /// The run's workflow type. The workflowType must be specified if you are running a READY2RUN workflow. If you are running a PRIVATE workflow (default), you do not need to include the workflow type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowType")]
    public string? WorkflowType { get; init; }

    /// <summary>
    /// The ID of a run to duplicate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runId")]
    public string? RunId { get; init; }

    /// <summary>
    /// A service role for the run. The roleArn requires access to Amazon Web Services HealthOmics, S3, Cloudwatch logs, and EC2. An example roleArn is arn:aws:iam::123456789012:role/omics-service-role-serviceRole-W8O1XMPL7QZ. In this example, the Amazon Web Services account ID is 123456789012 and the role name is omics-service-role-serviceRole-W8O1XMPL7QZ.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A name for the run. This is recommended to view and organize runs in the Amazon Web Services HealthOmics console and CloudWatch logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Identifier of the cache associated with this run. If you don't specify a cache ID, no task outputs are cached for this run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheId")]
    public string? CacheId { get; init; }

    /// <summary>
    /// The cache behavior for the run. You specify this value if you want to override the default behavior for the cache. You had set the default value when you created the cache. For more information, see Run cache behavior in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheBehavior")]
    public string? CacheBehavior { get; init; }

    /// <summary>
    /// The run's group ID. Use a run group to cap the compute resources (and number of concurrent runs) for the runs that you add to the run group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runGroupId")]
    public string? RunGroupId { get; init; }

    /// <summary>
    /// Use the run priority (highest: 1) to establish the order of runs in a run group when you start a run. If multiple runs share the same priority, the run that was initiated first will have the higher priority. Runs that do not belong to a run group can be assigned a priority. The priorities of these runs are ranked among other runs that are not in a run group. For more information, see Run priority in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// Parameters for the run. The run needs all required parameters and can include optional parameters. The run cannot include any parameters that are not defined in the parameter template. To retrieve parameters from the run, use the GetRun API operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The STATIC storage capacity (in gibibytes, GiB) for this run. The default run storage capacity is 1200 GiB. If your requested storage capacity is unavailable, the system rounds up the value to the nearest 1200 GiB multiple. If the requested storage capacity is still unavailable, the system rounds up the value to the nearest 2400 GiB multiple. This field is not required if the storage type is DYNAMIC (the system ignores any value that you enter).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageCapacity")]
    public int? StorageCapacity { get; init; }

    /// <summary>
    /// An output S3 URI for the run. The S3 bucket must be in the same region as the workflow. The role ARN must have permission to write to this S3 bucket.
    /// </summary>
    [JsonPropertyName("outputUri")]
    public required string OutputUri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A log level for the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logLevel")]
    public string? LogLevel { get; init; }

    /// <summary>
    /// Tags for the run. You can add up to 50 tags per run. For more information, see Adding a tag in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An idempotency token used to dedupe retry requests so that duplicate runs are not created.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The retention mode for the run. The default value is RETAIN. Amazon Web Services HealthOmics stores a fixed number of runs that are available to the console and API. In the default mode (RETAIN), you need to remove runs manually when the number of run exceeds the maximum. If you set the retention mode to REMOVE, Amazon Web Services HealthOmics automatically removes runs (that have mode set to REMOVE) when the number of run exceeds the maximum. All run logs are available in CloudWatch logs, if you need information about a run that is no longer available to the API. For more information about re
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionMode")]
    public string? RetentionMode { get; init; }

    /// <summary>
    /// The storage type for the run. If you set the storage type to DYNAMIC, Amazon Web Services HealthOmics dynamically scales the storage up or down, based on file system utilization. By default, the run uses STATIC storage type, which allocates a fixed amount of storage. For more information about DYNAMIC and STATIC storage, see Run storage types in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The 12-digit account ID of the workflow owner that is used for running a shared workflow. The workflow owner ID can be retrieved using the GetShare API operation. If you are the workflow owner, you do not need to include this ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowOwnerId")]
    public string? WorkflowOwnerId { get; init; }

    /// <summary>
    /// The name of the workflow version. Use workflow versions to track and organize changes to the workflow. If your workflow has multiple versions, the run uses the default version unless you specify a version name. To learn more, see Workflow versioning in the Amazon Web Services HealthOmics User Guide.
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
    /// Optional configuration for enabling scratch ephemeral storage mounted at /tmp. If not specified, this will default to SHARED. This configuration is applicable only for CPU tasks. For tasks using GPUs, scratch storage is always LOCAL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scratchStorageMode")]
    public string? ScratchStorageMode { get; init; }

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
    /// You can control the path prefixes that the service adds beneath outputUri. If you don't specify a value, the service uses SERVICE_DEFINED, which adds a run-specific prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputUriPrefixMode")]
    public string? OutputUriPrefixMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkflowId.ValueEquals(other.WorkflowId)
            && WorkflowType.ValueEquals(other.WorkflowType)
            && RunId.ValueEquals(other.RunId)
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
            && Tags.ValueEquals(other.Tags)
            && RequestId.ValueEquals(other.RequestId)
            && RetentionMode.ValueEquals(other.RetentionMode)
            && StorageType.ValueEquals(other.StorageType)
            && WorkflowOwnerId.ValueEquals(other.WorkflowOwnerId)
            && WorkflowVersionName.ValueEquals(other.WorkflowVersionName)
            && NetworkingMode.ValueEquals(other.NetworkingMode)
            && ScratchStorageMode.ValueEquals(other.ScratchStorageMode)
            && ConfigurationName.ValueEquals(other.ConfigurationName)
            && SessionPolicy.ValueEquals(other.SessionPolicy)
            && EngineSettings.ValueEquals(other.EngineSettings)
            && OutputUriPrefixMode.ValueEquals(other.OutputUriPrefixMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkflowId);
        hash.AddValue(WorkflowType);
        hash.AddValue(RunId);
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
        hash.AddValue(Tags);
        hash.AddValue(RequestId);
        hash.AddValue(RetentionMode);
        hash.AddValue(StorageType);
        hash.AddValue(WorkflowOwnerId);
        hash.AddValue(WorkflowVersionName);
        hash.AddValue(NetworkingMode);
        hash.AddValue(ScratchStorageMode);
        hash.AddValue(ConfigurationName);
        hash.AddValue(SessionPolicy);
        hash.AddValue(EngineSettings);
        hash.AddValue(OutputUriPrefixMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
