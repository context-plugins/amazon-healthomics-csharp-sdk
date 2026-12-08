using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record RunBatchListItem
{
    /// <summary>
    /// The customer-provided identifier for the run configuration. Use this to correlate results back to the input configuration provided in inlineSettings or s3UriSettings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runSettingId")]
    public string? RunSettingId { get; init; }

    /// <summary>
    /// The HealthOmics-generated identifier for the workflow run. Empty if submission failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runId")]
    public string? RunId { get; init; }

    /// <summary>
    /// The universally unique identifier (UUID) for the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runInternalUuid")]
    public string? RunInternalUuid { get; init; }

    /// <summary>
    /// The unique ARN of the workflow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runArn")]
    public string? RunArn { get; init; }

    /// <summary>
    /// The submission outcome for this run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submissionStatus")]
    public string? SubmissionStatus { get; init; }

    /// <summary>
    /// The error category for a failed submission. See the run-level failure table in the HealthOmics User Guide for details on each value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submissionFailureReason")]
    public string? SubmissionFailureReason { get; init; }

    /// <summary>
    /// A detailed message describing the submission failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submissionFailureMessage")]
    public string? SubmissionFailureMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
