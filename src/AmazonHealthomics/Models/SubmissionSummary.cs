using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record SubmissionSummary
{
    /// <summary>
    /// The number of successful start submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulStartSubmissionCount")]
    public int? SuccessfulStartSubmissionCount { get; init; }

    /// <summary>
    /// The number of failed start submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedStartSubmissionCount")]
    public int? FailedStartSubmissionCount { get; init; }

    /// <summary>
    /// The number of pending start submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingStartSubmissionCount")]
    public int? PendingStartSubmissionCount { get; init; }

    /// <summary>
    /// The number of successful cancel submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulCancelSubmissionCount")]
    public int? SuccessfulCancelSubmissionCount { get; init; }

    /// <summary>
    /// The number of failed cancel submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedCancelSubmissionCount")]
    public int? FailedCancelSubmissionCount { get; init; }

    /// <summary>
    /// The number of successful delete submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulDeleteSubmissionCount")]
    public int? SuccessfulDeleteSubmissionCount { get; init; }

    /// <summary>
    /// The number of failed delete submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedDeleteSubmissionCount")]
    public int? FailedDeleteSubmissionCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
