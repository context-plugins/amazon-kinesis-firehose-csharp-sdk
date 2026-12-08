using System.Net.Http;

namespace AmazonKinesisFirehose.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
