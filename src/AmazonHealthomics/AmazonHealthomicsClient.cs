using System.Net.Http;
using AmazonHealthomics.Api;
using AmazonHealthomics.Core;
using AmazonHealthomics.Core.Configuration;
using AmazonHealthomics.Core.Logging;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Omics. 4 operation(s).
/// </summary>
public sealed class AmazonHealthomicsClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonHealthomicsClient(HttpClient httpClient, AmazonHealthomicsClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonHealthomicsClient/2022-11-28 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2022-11-28"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_HEALTHOMICS_LOG"),
            "AmazonHealthomicsClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AnnotationStore AnnotationStore => field ??= new AnnotationStore(_rawClient, _server, _auth);

    public AnnotationStores AnnotationStores => field ??= new AnnotationStores(_rawClient, _server, _auth);

    public ConfigurationApi ConfigurationApi => field ??= new ConfigurationApi(_rawClient, _server, _auth);

    public Import Import => field ??= new Import(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Referencestore Referencestore => field ??= new Referencestore(_rawClient, _server, _auth);

    public Referencestores Referencestores => field ??= new Referencestores(_rawClient, _server, _auth);

    public Run Run => field ??= new Run(_rawClient, _server, _auth);

    public RunGroup RunGroup => field ??= new RunGroup(_rawClient, _server, _auth);

    public Runbatch Runbatch => field ??= new Runbatch(_rawClient, _server, _auth);

    public Runcache Runcache => field ??= new Runcache(_rawClient, _server, _auth);

    public S3Accesspolicy S3Accesspolicy => field ??= new S3Accesspolicy(_rawClient, _server, _auth);

    public Sequencestore Sequencestore => field ??= new Sequencestore(_rawClient, _server, _auth);

    public Sequencestores Sequencestores => field ??= new Sequencestores(_rawClient, _server, _auth);

    public Share Share => field ??= new Share(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public VariantStore VariantStore => field ??= new VariantStore(_rawClient, _server, _auth);

    public VariantStores VariantStores => field ??= new VariantStores(_rawClient, _server, _auth);

    public VersionApi VersionApi => field ??= new VersionApi(_rawClient, _server, _auth);

    public Workflow Workflow => field ??= new Workflow(_rawClient, _server, _auth);
}
