namespace AmazonHealthomics.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the DeleteConfiguration operation.
/// </summary>
public sealed record DeleteConfigurationRequest
{
    /// <summary>
    /// Configuration name to delete.
    /// </summary>
    public required string Name { get; init; }
}
