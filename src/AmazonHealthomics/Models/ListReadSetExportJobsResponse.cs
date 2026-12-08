using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record ListReadSetExportJobsResponse
{
    /// <summary>
    /// A pagination token that's included if more results are available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of jobs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exportJobs")]
    public IReadOnlyList<ExportReadSetJobDetail>? ExportJobs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListReadSetExportJobsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && ExportJobs.ValueEquals(other.ExportJobs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(ExportJobs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
