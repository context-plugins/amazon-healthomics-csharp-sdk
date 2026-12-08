using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record CompleteReadSetUploadPartListItem
{
    /// <summary>
    /// A number identifying the part in a read set upload.
    /// </summary>
    [JsonPropertyName("partNumber")]
    public required int PartNumber { get; init; }

    /// <summary>
    /// The source file of the part being uploaded.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
