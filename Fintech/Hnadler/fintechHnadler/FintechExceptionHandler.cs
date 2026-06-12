using Fintech.Domain.Exception;
using Fintech.Hnadler.InterfaceHandler;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Hnadler.fintechHnadler;

public class FintechExceptionHandler : Microsoft.AspNetCore.Diagnostics.IExceptionHandler
{
    private readonly ILogger<FintechExceptionHandler> logger;

    public FintechExceptionHandler(ILogger<FintechExceptionHandler> logger)
    {
        this.logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, titulo) = exception switch
        {
            KeyNotFoundException => (404, "Recurso não encontrado"),
            UnauthorizedAccessException => (401, "Não autorizado"),
            InvalidOperationException => (409, "Operação inválida"),
            ArgumentException => (400, "Argumento inválido"),
            DomainException => (422, "Regra de negócio violada"), 
            _ => (500, "Erro interno do servidor")
        };

        if (status == 500)
        {
            logger.LogError(exception, "Ocorreu um erro inesperado.");
        }
        else
        {
            logger.LogWarning(exception, "Ocorreu um erro conhecido: {Message}", exception.Message);
        }
        var problem = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };
        httpContext.Response.ContentType = "application/problem+json";
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
