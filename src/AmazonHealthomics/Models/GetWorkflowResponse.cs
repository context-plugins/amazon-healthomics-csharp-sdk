using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record GetWorkflowResponse
{
    /// <summary>
    /// The workflow's ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The workflow's ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The workflow's status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The workflow's type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The workflow's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The workflow's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The workflow's engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The workflow's definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definition")]
    public string? Definition { get; init; }

    /// <summary>
    /// The path of the main definition file for the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("main")]
    public string? Main { get; init; }

    /// <summary>
    /// The workflow's digest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("digest")]
    public string? Digest { get; init; }

    /// <summary>
    /// The workflow's parameter template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterTemplate")]
    public IReadOnlyDictionary<string, WorkflowParameter>? ParameterTemplate
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The default static storage capacity (in gibibytes) for runs that use this workflow or workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageCapacity")]
    public int? StorageCapacity { get; init; }

    /// <summary>
    /// When the workflow was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The workflow's status message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The workflow's tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Gets metadata for the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The computational accelerator specified to run the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accelerators")]
    public string? Accelerators { get; init; }

    /// <summary>
    /// The default storage type for runs using this workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The universally unique identifier (UUID) value for this workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerRegistryMap")]
    public ContainerRegistryMap? ContainerRegistryMap { get; init; }

    /// <summary>
    /// The README content for the workflow, providing documentation and usage information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readme")]
    public string? Readme { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionRepositoryDetails")]
    public DefinitionRepositoryDetails? DefinitionRepositoryDetails { get; init; }

    /// <summary>
    /// The path to the workflow README markdown file within the repository. This file provides documentation and usage information for the workflow. If not specified, the README.md file from the root directory of the repository will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmePath")]
    public string? ReadmePath { get; init; }

    /// <summary>
    /// The list of Nextflow profiles that are available for this workflow. Profiles allow you to select predefined configuration settings at runtime.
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

    public virtual bool Equals(GetWorkflowResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Engine.ValueEquals(other.Engine)
            && Definition.ValueEquals(other.Definition)
            && Main.ValueEquals(other.Main)
            && Digest.ValueEquals(other.Digest)
            && ParameterTemplate.ValueEquals(other.ParameterTemplate)
            && StorageCapacity.ValueEquals(other.StorageCapacity)
            && CreationTime.ValueEquals(other.CreationTime)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && Tags.ValueEquals(other.Tags)
            && Metadata.ValueEquals(other.Metadata)
            && Accelerators.ValueEquals(other.Accelerators)
            && StorageType.ValueEquals(other.StorageType)
            && Uuid.ValueEquals(other.Uuid)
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
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Engine);
        hash.AddValue(Definition);
        hash.AddValue(Main);
        hash.AddValue(Digest);
        hash.AddValue(ParameterTemplate);
        hash.AddValue(StorageCapacity);
        hash.AddValue(CreationTime);
        hash.AddValue(StatusMessage);
        hash.AddValue(Tags);
        hash.AddValue(Metadata);
        hash.AddValue(Accelerators);
        hash.AddValue(StorageType);
        hash.AddValue(Uuid);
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
