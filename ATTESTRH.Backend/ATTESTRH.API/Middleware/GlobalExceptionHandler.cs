using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ATTESTRH.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

        var problemDetails = new ProblemDetails();
        problemDetails.Instance = httpContext.Request.Path;

        switch (exception)
        {
            case UnauthorizedAccessException:
                problemDetails.Title = "Accès non autorisé";
                problemDetails.Status = (int)HttpStatusCode.Unauthorized;
                problemDetails.Detail = exception.Message;
                break;

            case ArgumentException:
                problemDetails.Title = "Erreur de validation";
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Detail = exception.Message;
                break;

            case KeyNotFoundException:
                problemDetails.Title = "Ressource non trouvée";
                problemDetails.Status = (int)HttpStatusCode.NotFound;
                problemDetails.Detail = exception.Message;
                break;

            default:
                problemDetails.Title = "Erreur interne du serveur";
                problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                problemDetails.Detail = httpContext.RequestServices
                    .GetRequiredService<IHostEnvironment>().IsDevelopment()
                    ? exception.Message
                    : "Une erreur s'est produite lors du traitement de votre demande.";
                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
