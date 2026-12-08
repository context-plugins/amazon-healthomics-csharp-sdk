using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record DefinitionRepositoryDetails
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connection to the source code repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionArn")]
    public string? ConnectionArn { get; init; }

    /// <summary>
    /// The full repository identifier, including the repository owner and name. For example, 'repository-owner/repository-name'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullRepositoryId")]
    public string? FullRepositoryId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceReference")]
    public SourceReference? SourceReference { get; init; }

    /// <summary>
    /// The provider type of the source code repository, such as Bitbucket, GitHub, GitHubEnterpriseServer, GitLab, and GitLabSelfManaged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerType")]
    public string? ProviderType { get; init; }

    /// <summary>
    /// The endpoint URL of the source code repository provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerEndpoint")]
    public string? ProviderEndpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
