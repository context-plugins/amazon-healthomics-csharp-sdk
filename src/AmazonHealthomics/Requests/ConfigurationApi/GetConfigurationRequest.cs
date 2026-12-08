namespace AmazonHealthomics.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the GetConfiguration operation.
/// </summary>
public sealed record GetConfigurationRequest
{
    /// <summary>
    /// Configuration name to retrieve.
    /// </summary>
    public required string Name { get; init; }
}
