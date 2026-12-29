using System.Diagnostics;
using Serilog.Context;

namespace EthiopianLegal.API.Middleware;

/// <summary>
/// Reads or creates a request correlation identifier, echoes it in the response
/// and adds it to every log entry of the request.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    /// <summary>Response header that carries the correlation identifier.</summary>
    public const string HeaderName = "X-Request-Id";

    /// <summary>Key used in <see cref="HttpContext.Items"/>.</summary>
    public const string ItemKey = "CorrelationId";

    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var correlationId = ResolveCorrelationId(context);
        context.TraceIdentifier = correlationId;
        context.Items[ItemKey] = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(HeaderName, out var values))
        {
            var provided = values.ToString().Trim();
            if (provided.Length is > 0 and <= 100)
            {
                return provided;
            }
        }

        return Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");
    }
}
