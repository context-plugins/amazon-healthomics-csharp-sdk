using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the CreateConfiguration operation.
/// </summary>
public sealed record CreateConfigurationRequest
{
    public ConfigurationRequest? Body { get; init; }
}
