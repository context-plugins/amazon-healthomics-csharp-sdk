using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record RunBatchRequest
{
    /// <summary>
    /// An optional user-friendly name for the run batch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("batchName")]
    public string? BatchName { get; init; }

    /// <summary>
    /// A client token used to deduplicate retry requests and prevent duplicate batches from being created.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amazon Web Services tags to associate with the batch resource. These tags are not inherited by individual runs. To tag individual runs, use defaultRunSetting.runTags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("defaultRunSetting")]
    public required DefaultRunSetting DefaultRunSetting
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("batchRunSettings")]
    public required BatchRunSettings BatchRunSettings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunBatchRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BatchName.ValueEquals(other.BatchName)
            && RequestId.ValueEquals(other.RequestId)
            && Tags.ValueEquals(other.Tags)
            && DefaultRunSetting.ValueEquals(other.DefaultRunSetting)
            && BatchRunSettings.ValueEquals(other.BatchRunSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BatchName);
        hash.AddValue(RequestId);
        hash.AddValue(Tags);
        hash.AddValue(DefaultRunSetting);
        hash.AddValue(BatchRunSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
