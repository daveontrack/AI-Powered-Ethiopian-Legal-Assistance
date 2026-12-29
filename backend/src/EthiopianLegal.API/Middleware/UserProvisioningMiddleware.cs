using EthiopianLegal.Application.Identity;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Middleware;

/// <summary>
/// Runs after authentication on <c>/api/v1</c> requests. It creates the caller profile on
/// first use and stops suspended or deactivated accounts with a 403 problem response.
/// The caller may still read its own status at <c>GET /api/v1/auth/me</c>.
/// </summary>
public sealed class UserProvisioningMiddleware(RequestDelegate next)
{
    private const string ApiPrefix = "/api/v1";
    private const string OwnStatusPath = "/api/v1/auth/me";

    public async Task InvokeAsync(HttpContext context, UserAccountService accounts)
    {
        if (context.User.Identity?.IsAuthenticated == true &&
            context.Request.Path.StartsWithSegments(ApiPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var profile = await accounts.GetOrCreateProfileAsync(context.RequestAborted);

            if (profile.Status != UserAccountStatus.Active && !IsOwnStatusRequest(context.Request))
            {
                await WriteBlockedAsync(context, profile.Status);
                return;
            }
        }

        await next(context);
    }

    private static bool IsOwnStatusRequest(HttpRequest request) =>
        HttpMethods.IsGet(request.Method) &&
        string.Equals(request.Path.Value?.TrimEnd('/'), OwnStatusPath, StringComparison.OrdinalIgnoreCase);

    private static async Task WriteBlockedAsync(HttpContext context, UserAccountStatus status)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;

        var suspended = status == UserAccountStatus.Suspended;
        var problemDetailsService = context.RequestServices.GetRequiredService<IProblemDetailsService>();

        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Account unavailable",
                Detail = suspended
                    ? "This account is suspended. Contact an administrator."
                    : "This account is deactivated.",
                Instance = context.Request.Path,
                Extensions =
                {
                    ["requestId"] = context.TraceIdentifier,
                    ["code"] = suspended ? "account_suspended" : "account_deactivated",
                    ["accountStatus"] = EnumText.ToStorage(status),
                },
            },
        });
    }
}
