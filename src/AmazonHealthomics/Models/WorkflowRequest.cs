using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record WorkflowRequest
{
    /// <summary>
    /// Name (optional but highly recommended) for the workflow to locate relevant information in the CloudWatch logs and Amazon Web Services HealthOmics console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description for the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The workflow engine for the workflow. By default, Amazon Web Services HealthOmics detects the engine automatically from your workflow definition. Provide a value if you have workflow definition files from more than one engine in your zip file, or to use WDL lenient. WDL lenient is designed to handle workflows migrated from Cromwell. It supports customer Cromwell directives and some non-conformant logic. For details, see Implicit type conversion in WDL lenient in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// A ZIP archive containing the main workflow definition file and dependencies that it imports for the workflow. You can use a file with a ://fileb prefix instead of the Base64 string. For more information, see Workflow definition requirements in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionZip")]
    public string? DefinitionZip { get; init; }

    /// <summary>
    /// The S3 URI of a definition for the workflow. The S3 bucket must be in the same region as the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionUri")]
    public string? DefinitionUri { get; init; }

    /// <summary>
    /// The path of the main definition file for the workflow. This parameter is not required if the ZIP archive contains only one workflow definition file, or if the main definition file is named “main”. An example path is: workflow-definition/main-file.wdl.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("main")]
    public string? Main { get; init; }

    /// <summary>
    /// A parameter template for the workflow. If this field is blank, Amazon Web Services HealthOmics will automatically parse the parameter template values from your workflow definition file. To override these service generated default values, provide a parameter template. To view an example of a parameter template, see Parameter template files in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterTemplate")]
    public IReadOnlyDictionary<string, WorkflowParameter>? ParameterTemplate
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The default static storage capacity (in gibibytes) for runs that use this workflow or workflow version. The storageCapacity can be overwritten at run time. The storage capacity is not required for runs with a DYNAMIC storage type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageCapacity")]
    public int? StorageCapacity { get; init; }

    /// <summary>
    /// Tags for the workflow. You can define up to 50 tags for the workflow. For more information, see Adding a tag in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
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
    /// The computational accelerator specified to run the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accelerators")]
    public string? Accelerators { get; init; }

    /// <summary>
    /// The default storage type for runs that use this workflow. The storageType can be overridden at run time. DYNAMIC storage dynamically scales the storage up or down, based on file system utilization. STATIC storage allocates a fixed amount of storage. For more information about dynamic and static storage types, see Run storage types in the Amazon Web Services HealthOmics User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageType")]
    public string? StorageType { get; init; }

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
    /// The markdown content for the workflow's README file. This provides documentation and usage information for users of the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmeMarkdown")]
    public string? ReadmeMarkdown { get; init; }

    /// <summary>
    /// The path to the workflow parameter template JSON file within the repository. This file defines the input parameters for runs that use this workflow. If not specified, the workflow will be created without a parameter template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterTemplatePath")]
    public string? ParameterTemplatePath { get; init; }

    /// <summary>
    /// The path to the workflow README markdown file within the repository. This file provides documentation and usage information for the workflow. If not specified, the README.md file from the root directory of the repository will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmePath")]
    public string? ReadmePath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definitionRepository")]
    public DefinitionRepository? DefinitionRepository { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the expected owner of the S3 bucket that contains the workflow definition. If not specified, the service skips the validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflowBucketOwnerId")]
    public string? WorkflowBucketOwnerId { get; init; }

    /// <summary>
    /// The S3 URI of the README file for the workflow. This file provides documentation and usage information for the workflow. Requirements include: The S3 URI must begin with s3://USER-OWNED-BUCKET/ The requester must have access to the S3 bucket and object. The max README content length is 500 KiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readmeUri")]
    public string? ReadmeUri { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkflowRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Engine.ValueEquals(other.Engine)
            && DefinitionZip.ValueEquals(other.DefinitionZip)
            && DefinitionUri.ValueEquals(other.DefinitionUri)
            && Main.ValueEquals(other.Main)
            && ParameterTemplate.ValueEquals(other.ParameterTemplate)
            && StorageCapacity.ValueEquals(other.StorageCapacity)
            && Tags.ValueEquals(other.Tags)
            && RequestId.ValueEquals(other.RequestId)
            && Accelerators.ValueEquals(other.Accelerators)
            && StorageType.ValueEquals(other.StorageType)
            && ContainerRegistryMap.ValueEquals(other.ContainerRegistryMap)
            && ContainerRegistryMapUri.ValueEquals(other.ContainerRegistryMapUri)
            && ReadmeMarkdown.ValueEquals(other.ReadmeMarkdown)
            && ParameterTemplatePath.ValueEquals(other.ParameterTemplatePath)
            && ReadmePath.ValueEquals(other.ReadmePath)
            && DefinitionRepository.ValueEquals(other.DefinitionRepository)
            && WorkflowBucketOwnerId.ValueEquals(other.WorkflowBucketOwnerId)
            && ReadmeUri.ValueEquals(other.ReadmeUri)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Engine);
        hash.AddValue(DefinitionZip);
        hash.AddValue(DefinitionUri);
        hash.AddValue(Main);
        hash.AddValue(ParameterTemplate);
        hash.AddValue(StorageCapacity);
        hash.AddValue(Tags);
        hash.AddValue(RequestId);
        hash.AddValue(Accelerators);
        hash.AddValue(StorageType);
        hash.AddValue(ContainerRegistryMap);
        hash.AddValue(ContainerRegistryMapUri);
        hash.AddValue(ReadmeMarkdown);
        hash.AddValue(ParameterTemplatePath);
        hash.AddValue(ReadmePath);
        hash.AddValue(DefinitionRepository);
        hash.AddValue(WorkflowBucketOwnerId);
        hash.AddValue(ReadmeUri);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
