using System.Net.Http;

namespace AmazonHealthomics.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
