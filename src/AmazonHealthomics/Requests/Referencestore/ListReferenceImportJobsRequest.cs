using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Referencestore;

/// <summary>
/// The inputs of the ListReferenceImportJobs operation.
/// </summary>
public sealed record ListReferenceImportJobsRequest
{
    /// <summary>
    /// The job's reference store ID.
    /// </summary>
    public required string ReferenceStoreId { get; init; }

    /// <summary>
    /// The maximum number of jobs to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public ReferencestoreImportjobsRequest? Body { get; init; }
}
