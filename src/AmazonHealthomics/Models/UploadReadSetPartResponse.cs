using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Models;

public record UploadReadSetPartResponse
{
    /// <summary>
    /// An identifier used to confirm that parts are being added to the intended upload.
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
