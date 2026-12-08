using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record GetWorkflowVersionResponse
{
    /// <summary>
    /// ARN of the workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The workflow's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowId")]
    public string? WorkflowId { get; init; }

    /// <summary>
    /// The workflow version name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionName")]
    public string? VersionName { get; init; }

    /// <summary>
    /// The accelerator for this workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accelerators")]
    public string? Accelerators { get; init; }

    /// <summary>
    /// When the workflow version was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// Description of the workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Definition of the workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definition")]
    public string? Definition { get; init; }

    /// <summary>
    /// The workflow version's digest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("digest")]
    public string? Digest { get; init; }

    /// <summary>
    /// The workflow engine for this workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The path of the main definition file for the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("main")]
    public string? Main { get; init; }

    /// <summary>
    /// The metadata for the workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The parameter template for the workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterTemplate")]
    public IReadOnlyDictionary<string, WorkflowParameter>? ParameterTemplate
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The workflow version status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The workflow version status message
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The default storage type for the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The default run storage capacity for static storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageCapacity")]
    public int? StorageCapacity { get; init; }

    /// <summary>
    /// The workflow version type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The workflow version tags
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The universally unique identifier (UUID) value for this workflow version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    /// <summary>
    /// Amazon Web Services Id of the owner of the bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowBucketOwnerId")]
    public string? WorkflowBucketOwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerRegistryMap")]
    public ContainerRegistryMap? ContainerRegistryMap { get; init; }

    /// <summary>
    /// The README content for the workflow version, providing documentation and usage information specific to this version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readme")]
    public string? Readme { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionRepositoryDetails")]
    public DefinitionRepositoryDetails? DefinitionRepositoryDetails { get; init; }

    /// <summary>
    /// The path to the workflow version README markdown file within the repository. This file provides documentation and usage information for the workflow. If not specified, the README.md file from the root directory of the repository will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmePath")]
    public string? ReadmePath { get; init; }

    /// <summary>
    /// The list of Nextflow profiles that are available for this workflow version. Profiles allow you to select predefined configuration settings at runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profiles")]
    public IReadOnlyList<string>? Profiles { get; init; }

    /// <summary>
    /// A mapping of profile names to their parameter templates. Each profile defines its own set of parameters that you can use when starting a run with that profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileParameterTemplates")]
    public IReadOnlyDictionary<string, WorkflowParameter>? ProfileParameterTemplates
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetWorkflowVersionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && WorkflowId.ValueEquals(other.WorkflowId)
            && VersionName.ValueEquals(other.VersionName)
            && Accelerators.ValueEquals(other.Accelerators)
            && CreationTime.ValueEquals(other.CreationTime)
            && Description.ValueEquals(other.Description)
            && Definition.ValueEquals(other.Definition)
            && Digest.ValueEquals(other.Digest)
            && Engine.ValueEquals(other.Engine)
            && Main.ValueEquals(other.Main)
            && Metadata.ValueEquals(other.Metadata)
            && ParameterTemplate.ValueEquals(other.ParameterTemplate)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && StorageType.ValueEquals(other.StorageType)
            && StorageCapacity.ValueEquals(other.StorageCapacity)
            && Type.ValueEquals(other.Type)
            && Tags.ValueEquals(other.Tags)
            && Uuid.ValueEquals(other.Uuid)
            && WorkflowBucketOwnerId.ValueEquals(other.WorkflowBucketOwnerId)
            && ContainerRegistryMap.ValueEquals(other.ContainerRegistryMap)
            && Readme.ValueEquals(other.Readme)
            && DefinitionRepositoryDetails.ValueEquals(other.DefinitionRepositoryDetails)
            && ReadmePath.ValueEquals(other.ReadmePath)
            && Profiles.ValueEquals(other.Profiles)
            && ProfileParameterTemplates.ValueEquals(other.ProfileParameterTemplates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(WorkflowId);
        hash.AddValue(VersionName);
        hash.AddValue(Accelerators);
        hash.AddValue(CreationTime);
        hash.AddValue(Description);
        hash.AddValue(Definition);
        hash.AddValue(Digest);
        hash.AddValue(Engine);
        hash.AddValue(Main);
        hash.AddValue(Metadata);
        hash.AddValue(ParameterTemplate);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(StorageType);
        hash.AddValue(StorageCapacity);
        hash.AddValue(Type);
        hash.AddValue(Tags);
        hash.AddValue(Uuid);
        hash.AddValue(WorkflowBucketOwnerId);
        hash.AddValue(ContainerRegistryMap);
        hash.AddValue(Readme);
        hash.AddValue(DefinitionRepositoryDetails);
        hash.AddValue(ReadmePath);
        hash.AddValue(Profiles);
        hash.AddValue(ProfileParameterTemplates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
