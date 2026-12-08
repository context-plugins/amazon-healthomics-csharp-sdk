using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the ListVariantImportJobs operation.
/// </summary>
public sealed record ListVariantImportJobsRequest
{
    /// <summary>
    /// The maximum number of import jobs to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public ImportVariantsRequest? Body { get; init; }
}
