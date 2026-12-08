using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Extensions;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record SequencestoreUploadCompleteRequest
{
    /// <summary>
    /// The individual uploads or parts of a multipart upload.
    /// </summary>
    [JsonPropertyName("parts")]
    public required IReadOnlyList<CompleteReadSetUploadPartListItem> Parts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SequencestoreUploadCompleteRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parts.ValueEquals(other.Parts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
