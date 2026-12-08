using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record ReadSetUploadPartListItem
{
    /// <summary>
    /// The number identifying the part in an upload.
    /// </summary>
    [JsonPropertyName("partNumber")]
    public required int PartNumber { get; init; }

    /// <summary>
    /// The size of the the part in an upload.
    /// </summary>
    [JsonPropertyName("partSize")]
    public required int PartSize { get; init; }

    /// <summary>
    /// The origin of the part being direct uploaded.
    /// </summary>
    [JsonPropertyName("partSource")]
    public required string PartSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier used to confirm that parts are being added to the correct upload.
    /// </summary>
    [JsonPropertyName("checksum")]
    public required string Checksum
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time stamp for when a direct upload was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public string? CreationTime { get; init; }

    /// <summary>
    /// The time stamp for the most recent update to an uploaded part.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
