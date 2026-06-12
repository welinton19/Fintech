using Microsoft.AspNetCore.Http;

namespace Fintech.Hnadler.InterfaceHandler;

public interface IExceptionHandler
{
    ValueTask<bool> TryHandleAsync(HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken);
}
