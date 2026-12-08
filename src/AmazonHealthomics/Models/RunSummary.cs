using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record RunSummary
{
    /// <summary>
    /// The number of pending runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingRunCount")]
    public int? PendingRunCount { get; init; }

    /// <summary>
    /// The number of starting runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startingRunCount")]
    public int? StartingRunCount { get; init; }

    /// <summary>
    /// The number of running runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningRunCount")]
    public int? RunningRunCount { get; init; }

    /// <summary>
    /// The number of stopping runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppingRunCount")]
    public int? StoppingRunCount { get; init; }

    /// <summary>
    /// The number of completed runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedRunCount")]
    public int? CompletedRunCount { get; init; }

    /// <summary>
    /// The number of deleted runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletedRunCount")]
    public int? DeletedRunCount { get; init; }

    /// <summary>
    /// The number of failed runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedRunCount")]
    public int? FailedRunCount { get; init; }

    /// <summary>
    /// The number of cancelled runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancelledRunCount")]
    public int? CancelledRunCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
