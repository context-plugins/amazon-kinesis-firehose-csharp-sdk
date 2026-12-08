using System.Threading;
using System.Threading.Tasks;
using AmazonKinesisFirehose.Core.Models;

namespace AmazonKinesisFirehose.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
