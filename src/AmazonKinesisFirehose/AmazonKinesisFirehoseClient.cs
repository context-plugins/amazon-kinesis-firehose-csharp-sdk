using System.Net.Http;
using AmazonKinesisFirehose.Api;
using AmazonKinesisFirehose.Core;
using AmazonKinesisFirehose.Core.Configuration;
using AmazonKinesisFirehose.Core.Logging;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Kinesis Firehose. 9 operation(s).
/// </summary>
public sealed class AmazonKinesisFirehoseClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonKinesisFirehoseClient(HttpClient httpClient, AmazonKinesisFirehoseClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonKinesisFirehoseClient/2015-08-04 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-08-04"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_KINESIS_FIREHOSE_LOG"),
            "AmazonKinesisFirehoseClient",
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

    public DeliveryStreams DeliveryStreams => field ??= new DeliveryStreams(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);
}
