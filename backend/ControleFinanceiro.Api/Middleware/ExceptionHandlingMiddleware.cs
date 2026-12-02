using Microsoft.AspNetCore.Mvc;
using ControleFinanceiro.Application.Exceptions;

namespace ControleFinanceiro.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);

            if (context.Response.StatusCode == StatusCodes.Status404NotFound && !context.Response.HasStarted && context.Response.ContentType == null)
            {
                context.Response.ContentType = "application/problem+json";
                var problem = CreateProblemDetails(
                    context,
                    "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    "Não Encontrado",
                    StatusCodes.Status404NotFound,
                    $"O recurso '{context.Request.Path}' não foi encontrado.");
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro capturado no middleware de exceções: {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        if (context.Response.HasStarted)
            return;

        int statusCode;
        string title;
        string detail;
        string type;

        switch (ex)
        {
            case NaoEncontradoException nfe:
                statusCode = StatusCodes.Status404NotFound;
                title = "Não Encontrado";
                detail = nfe.Message;
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.4";
                break;

            case ValidacaoException ve:
                statusCode = StatusCodes.Status422UnprocessableEntity;
                title = "Erro de Validação";
                detail = ve.Message;
                type = "https://tools.ietf.org/html/rfc4918#section-11.2";
                break;

            case ConflitoException ce:
                statusCode = StatusCodes.Status409Conflict;
                title = "Conflito";
                detail = ce.Message;
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.8";
                break;

            case CredenciaisInvalidasException cie:
                statusCode = StatusCodes.Status401Unauthorized;
                title = "Não Autorizado";
                detail = cie.Message;
                type = "https://tools.ietf.org/html/rfc7235#section-3.1";
                break;

            case ProibidoException pe:
                statusCode = StatusCodes.Status403Forbidden;
                title = "Acesso Proibido";
                detail = pe.Message;
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.3";
                break;

            case UnauthorizedAccessException uae:
                statusCode = StatusCodes.Status401Unauthorized;
                title = "Não Autorizado";
                detail = uae.Message;
                type = "https://tools.ietf.org/html/rfc7235#section-3.1";
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                title = "Erro Interno do Servidor";
                detail = "Ocorreu um erro interno inesperado.";
                type = "https://tools.ietf.org/html/rfc7231#section-6.6.1";
                break;
        }

        // Preserva headers de CORS adicionados antes da exceção para que o navegador consiga ler a resposta de erro.
        var preservedHeaders = context.Response.Headers
            .Where(h => h.Key.StartsWith("Access-Control-", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(h.Key, "Vary", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        context.Response.Clear();

        foreach (var header in preservedHeaders)
        {
            context.Response.Headers[header.Key] = header.Value;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = CreateProblemDetails(context, type, title, statusCode, detail);
        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static ProblemDetails CreateProblemDetails(
        HttpContext context,
        string type,
        string title,
        int statusCode,
        string detail)
    {
        var correlationId = context.Items[RequestObservabilityMiddleware.CorrelationIdHeader]?.ToString()
                            ?? context.TraceIdentifier;

        var problemDetails = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = context.Request.Path
        };
        problemDetails.Extensions["correlationId"] = correlationId;
        return problemDetails;
    }
}
