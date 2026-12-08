using System.Threading;
using System.Threading.Tasks;
using AmazonHealthomics.Core.Models;

namespace AmazonHealthomics.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
