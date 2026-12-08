using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record GetBatchResponse
{
    /// <summary>
    /// The identifier portion of the run batch ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The unique ARN of the run batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The universally unique identifier (UUID) for the run batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public string? Uuid { get; init; }

    /// <summary>
    /// The optional user-friendly name of the batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The current status of the run batch. Possible values: CREATING (initial setup), PENDING (ready to submit runs), SUBMITTING (submitting runs), INPROGRESS (runs executing), STOPPING (cancellation in progress), PROCESSED (all runs completed), CANCELLED (batch cancelled), FAILED (batch failed), RUNS_DELETING (deleting runs), RUNS_DELETE_FAILED (run deletion failed for some or all runs), RUNS_DELETED (runs deleted).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Amazon Web Services tags associated with the run batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The total number of runs in the batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalRuns")]
    public int? TotalRuns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultRunSetting")]
    public DefaultRunSetting? DefaultRunSetting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submissionSummary")]
    public SubmissionSummary? SubmissionSummary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runSummary")]
    public RunSummary? RunSummary { get; init; }

    /// <summary>
    /// The timestamp when the batch was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The timestamp when all run submissions completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submittedTime")]
    public DateTimeOffset? SubmittedTime { get; init; }

    /// <summary>
    /// The timestamp when all run executions completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processedTime")]
    public DateTimeOffset? ProcessedTime { get; init; }

    /// <summary>
    /// The timestamp when the batch transitioned to a FAILED status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedTime")]
    public DateTimeOffset? FailedTime { get; init; }

    /// <summary>
    /// A description of the batch failure. Present only when status is FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBatchResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Uuid.ValueEquals(other.Uuid)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && TotalRuns.ValueEquals(other.TotalRuns)
            && DefaultRunSetting.ValueEquals(other.DefaultRunSetting)
            && SubmissionSummary.ValueEquals(other.SubmissionSummary)
            && RunSummary.ValueEquals(other.RunSummary)
            && CreationTime.ValueEquals(other.CreationTime)
            && SubmittedTime.ValueEquals(other.SubmittedTime)
            && ProcessedTime.ValueEquals(other.ProcessedTime)
            && FailedTime.ValueEquals(other.FailedTime)
            && FailureReason.ValueEquals(other.FailureReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(Uuid);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(TotalRuns);
        hash.AddValue(DefaultRunSetting);
        hash.AddValue(SubmissionSummary);
        hash.AddValue(RunSummary);
        hash.AddValue(CreationTime);
        hash.AddValue(SubmittedTime);
        hash.AddValue(ProcessedTime);
        hash.AddValue(FailedTime);
        hash.AddValue(FailureReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
