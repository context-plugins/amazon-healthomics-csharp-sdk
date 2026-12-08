namespace AmazonHealthomics.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the ListConfigurations operation.
/// </summary>
public sealed record ListConfigurationsRequest
{
    /// <summary>
    /// Maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Pagination token for retrieving next page of results.
    /// </summary>
    public string? StartingToken { get; init; }
}
