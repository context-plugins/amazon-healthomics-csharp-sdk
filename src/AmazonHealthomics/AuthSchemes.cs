using AmazonHealthomics.Core;
using AmazonHealthomics.Core.Authentication;
using AmazonHealthomics.Core.Authentication.ApiKey;

namespace AmazonHealthomics;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonHealthomicsClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_HEALTHOMICS_SIGV4"));
    }
}
