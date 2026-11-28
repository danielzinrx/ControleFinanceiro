using System.Diagnostics;

namespace ControleFinanceiro.Api.Middleware;

/// <summary>
/// Middleware para rastreabilidade (X-Correlation-Id), headers básicos de segurança
/// e registro estruturado de requisições HTTP.
/// </summary>
public class RequestObservabilityMiddleware(
    RequestDelegate next,
    ILogger<RequestObservabilityMiddleware> logger)
{
    public const string CorrelationIdHeader = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[CorrelationIdHeader].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = context.TraceIdentifier;
        }

        context.Items[CorrelationIdHeader] = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[CorrelationIdHeader] = correlationId;
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["Referrer-Policy"] = "no-referrer";
            return Task.CompletedTask;
        });

        var sw = Stopwatch.StartNew();
        await next(context);
        sw.Stop();

        var statusCode = context.Response.StatusCode;
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "/";

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                "HTTP {Method} {Path} respondeu {StatusCode} em {ElapsedMs}ms (CorrelationId={CorrelationId})",
                method, path, statusCode, sw.ElapsedMilliseconds, correlationId);
        }
        else if (statusCode >= StatusCodes.Status400BadRequest)
        {
            logger.LogWarning(
                "HTTP {Method} {Path} respondeu {StatusCode} em {ElapsedMs}ms (CorrelationId={CorrelationId})",
                method, path, statusCode, sw.ElapsedMilliseconds, correlationId);
        }
        else
        {
            logger.LogInformation(
                "HTTP {Method} {Path} respondeu {StatusCode} em {ElapsedMs}ms (CorrelationId={CorrelationId})",
                method, path, statusCode, sw.ElapsedMilliseconds, correlationId);
        }
    }
}
