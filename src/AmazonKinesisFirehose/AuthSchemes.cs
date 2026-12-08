using AmazonKinesisFirehose.Core;
using AmazonKinesisFirehose.Core.Authentication;
using AmazonKinesisFirehose.Core.Authentication.ApiKey;

namespace AmazonKinesisFirehose;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonKinesisFirehoseClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_KINESIS_FIREHOSE_SIGV4"));
    }
}
