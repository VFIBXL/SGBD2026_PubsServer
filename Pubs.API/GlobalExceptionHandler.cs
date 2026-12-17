using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pubs.Application.Exceptions;
using Pubs.Domain.Exceptions;

namespace Pubs.API
{
    public sealed class GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,       // ← le service qui écrit le ProblemDetails
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext http, Exception exception, CancellationToken cancellationToken)
        {
            // 1. Exception → code HTTP + titre
            var (status, title) = Classify(exception);

            // 2. Log : Error (avec stack trace) pour 5xx, Warning pour 4xx
            if (status >= 500)
                logger.LogError(exception, "Erreur serveur sur {Method} {Path}", http.Request.Method, http.Request.Path);
            else
                logger.LogWarning("Erreur client {Status} : {Message}", status, exception.Message);

            // 3. Trop tard si la réponse a déjà commencé à partir
            if (http.Response.HasStarted)
                return false;

            // 4. Construire le ProblemDetails
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status < 500 ? exception.Message : null   // 5xx : rien de technique au client
            };

            http.Response.StatusCode = status;
            if (status == StatusCodes.Status503ServiceUnavailable)
                http.Response.Headers.RetryAfter = "5";

            // 5. Le service écrit la réponse et complète type / instance / traceId
            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = http,
                Exception = exception,
                ProblemDetails = problem
            });
        }

        internal static (int Status, string Title) Classify(Exception exception) => exception switch
        {
            DomainException => (StatusCodes.Status400BadRequest, "Requête invalide"),
            NotFoundException => (StatusCodes.Status404NotFound, "Ressource introuvable"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflit"),
            DataStoreUnavailableException => (StatusCodes.Status503ServiceUnavailable, "Service indisponible"),
            _ => (StatusCodes.Status500InternalServerError, "Erreur interne")
        };
    }
}
