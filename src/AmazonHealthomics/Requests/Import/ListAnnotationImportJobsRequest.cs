using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Import;

/// <summary>
/// The inputs of the ListAnnotationImportJobs operation.
/// </summary>
public sealed record ListAnnotationImportJobsRequest
{
    /// <summary>
    /// The maximum number of jobs to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specifies the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public ImportAnnotationsRequest? Body { get; init; }
}
