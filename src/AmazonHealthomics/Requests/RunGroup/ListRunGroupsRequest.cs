namespace AmazonHealthomics.Requests.RunGroup;

/// <summary>
/// The inputs of the ListRunGroups operation.
/// </summary>
public sealed record ListRunGroupsRequest
{
    /// <summary>
    /// The run groups' name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? StartingToken { get; init; }

    /// <summary>
    /// The maximum number of run groups to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
