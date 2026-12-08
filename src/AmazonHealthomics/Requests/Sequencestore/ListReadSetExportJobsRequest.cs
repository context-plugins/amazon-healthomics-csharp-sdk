using AmazonHealthomics.Models;

namespace AmazonHealthomics.Requests.Sequencestore;

/// <summary>
/// The inputs of the ListReadSetExportJobs operation.
/// </summary>
public sealed record ListReadSetExportJobsRequest
{
    /// <summary>
    /// The jobs' sequence store ID.
    /// </summary>
    public required string SequenceStoreId { get; init; }

    /// <summary>
    /// The maximum number of jobs to return in one page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specify the pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public SequencestoreExportjobsRequest? Body { get; init; }
}
