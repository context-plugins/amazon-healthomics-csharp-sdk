using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record WorkflowVersionRequest
{
    /// <summary>
    /// A name for the workflow version. Provide a version name that is unique for this workflow. You cannot change the name after HealthOmics creates the version. The version name must start with a letter or number and it can include upper-case and lower-case letters, numbers, hyphens, periods and underscores. The maximum length is 64 characters. You can use a simple naming scheme, such as version1, version2, version3. You can also match your workflow versions with your own internal versioning conventions, such as 2.7.0, 2.7.1, 2.7.2.
    /// </summary>
    [JsonPropertyName("versionName")]
    public required string VersionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A ZIP archive containing the main workflow definition file and dependencies that it imports for this workflow version. You can use a file with a ://fileb prefix instead of the Base64 string. For more information, see Workflow definition requirements in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionZip")]
    public string? DefinitionZip { get; init; }

    /// <summary>
    /// The S3 URI of a definition for this workflow version. The S3 bucket must be in the same region as this workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionUri")]
    public string? DefinitionUri { get; init; }

    /// <summary>
    /// The computational accelerator for this workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accelerators")]
    public string? Accelerators { get; init; }

    /// <summary>
    /// A description for this workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The workflow engine for this workflow version. This is only required if you have workflow definition files from more than one engine in your zip file. Otherwise, the service can detect the engine automatically from your workflow definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The path of the main definition file for this workflow version. This parameter is not required if the ZIP archive contains only one workflow definition file, or if the main definition file is named “main”. An example path is: workflow-definition/main-file.wdl.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("main")]
    public string? Main { get; init; }

    /// <summary>
    /// A parameter template for this workflow version. If this field is blank, Amazon Web Services HealthOmics will automatically parse the parameter template values from your workflow definition file. To override these service generated default values, provide a parameter template. To view an example of a parameter template, see Parameter template files in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterTemplate")]
    public IReadOnlyDictionary<string, WorkflowParameter>? ParameterTemplate
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An idempotency token to ensure that duplicate workflows are not created when Amazon Web Services HealthOmics submits retry requests.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default storage type for runs that use this workflow version. The storageType can be overridden at run time. DYNAMIC storage dynamically scales the storage up or down, based on file system utilization. STATIC storage allocates a fixed amount of storage. For more information about dynamic and static storage types, see Run storage types in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The default static storage capacity (in gibibytes) for runs that use this workflow version. The storageCapacity can be overwritten at run time. The storage capacity is not required for runs with a DYNAMIC storage type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageCapacity")]
    public int? StorageCapacity { get; init; }

    /// <summary>
    /// Tags for this workflow version. You can define up to 50 tags for the workflow. For more information, see Adding a tag in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Amazon Web Services Id of the owner of the S3 bucket that contains the workflow definition. You need to specify this parameter if your account is not the bucket owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowBucketOwnerId")]
    public string? WorkflowBucketOwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerRegistryMap")]
    public ContainerRegistryMap? ContainerRegistryMap { get; init; }

    /// <summary>
    /// (Optional) URI of the S3 location for the registry mapping file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerRegistryMapUri")]
    public string? ContainerRegistryMapUri { get; init; }

    /// <summary>
    /// The markdown content for the workflow version's README file. This provides documentation and usage information for users of this specific workflow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmeMarkdown")]
    public string? ReadmeMarkdown { get; init; }

    /// <summary>
    /// The path to the workflow version parameter template JSON file within the repository. This file defines the input parameters for runs that use this workflow version. If not specified, the workflow version will be created without a parameter template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterTemplatePath")]
    public string? ParameterTemplatePath { get; init; }

    /// <summary>
    /// The path to the workflow version README markdown file within the repository. This file provides documentation and usage information for the workflow. If not specified, the README.md file from the root directory of the repository will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmePath")]
    public string? ReadmePath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionRepository")]
    public DefinitionRepository? DefinitionRepository { get; init; }

    /// <summary>
    /// The S3 URI of the README file for the workflow version. This file provides documentation and usage information for the workflow version. Requirements include: The S3 URI must begin with s3://USER-OWNED-BUCKET/ The requester must have access to the S3 bucket and object. The max README content length is 500 KiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmeUri")]
    public string? ReadmeUri { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkflowVersionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VersionName.ValueEquals(other.VersionName)
            && DefinitionZip.ValueEquals(other.DefinitionZip)
            && DefinitionUri.ValueEquals(other.DefinitionUri)
            && Accelerators.ValueEquals(other.Accelerators)
            && Description.ValueEquals(other.Description)
            && Engine.ValueEquals(other.Engine)
            && Main.ValueEquals(other.Main)
            && ParameterTemplate.ValueEquals(other.ParameterTemplate)
            && RequestId.ValueEquals(other.RequestId)
            && StorageType.ValueEquals(other.StorageType)
            && StorageCapacity.ValueEquals(other.StorageCapacity)
            && Tags.ValueEquals(other.Tags)
            && WorkflowBucketOwnerId.ValueEquals(other.WorkflowBucketOwnerId)
            && ContainerRegistryMap.ValueEquals(other.ContainerRegistryMap)
            && ContainerRegistryMapUri.ValueEquals(other.ContainerRegistryMapUri)
            && ReadmeMarkdown.ValueEquals(other.ReadmeMarkdown)
            && ParameterTemplatePath.ValueEquals(other.ParameterTemplatePath)
            && ReadmePath.ValueEquals(other.ReadmePath)
            && DefinitionRepository.ValueEquals(other.DefinitionRepository)
            && ReadmeUri.ValueEquals(other.ReadmeUri)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VersionName);
        hash.AddValue(DefinitionZip);
        hash.AddValue(DefinitionUri);
        hash.AddValue(Accelerators);
        hash.AddValue(Description);
        hash.AddValue(Engine);
        hash.AddValue(Main);
        hash.AddValue(ParameterTemplate);
        hash.AddValue(RequestId);
        hash.AddValue(StorageType);
        hash.AddValue(StorageCapacity);
        hash.AddValue(Tags);
        hash.AddValue(WorkflowBucketOwnerId);
        hash.AddValue(ContainerRegistryMap);
        hash.AddValue(ContainerRegistryMapUri);
        hash.AddValue(ReadmeMarkdown);
        hash.AddValue(ParameterTemplatePath);
        hash.AddValue(ReadmePath);
        hash.AddValue(DefinitionRepository);
        hash.AddValue(ReadmeUri);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
