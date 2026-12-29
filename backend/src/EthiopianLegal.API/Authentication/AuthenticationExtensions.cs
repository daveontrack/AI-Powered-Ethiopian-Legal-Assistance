using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EthiopianLegal.API.Authentication;

/// <summary>
/// Supabase Auth integration. Access tokens are issued and signed by Supabase;
/// the API validates them against the project's OpenID Connect metadata and
/// enforces role policies.
/// </summary>
public static class AuthenticationExtensions
{
    /// <summary>Adds Supabase JWT authentication and the platform authorization policies.</summary>
    public static IServiceCollection AddSupabaseAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddOptions<SupabaseOptions>()
            .Bind(configuration.GetSection(SupabaseOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<SupabaseOptions>, SupabaseOptionsValidator>();

        var supabase = configuration.GetSection(SupabaseOptions.SectionName).Get<SupabaseOptions>()
            ?? new SupabaseOptions();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = supabase.Authority;
                options.Audience = supabase.Audience;
                options.RequireHttpsMetadata = supabase.RequireHttpsMetadata;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "sub",
                    RoleClaimType = SupabaseClaimsTransformation.RoleClaimType,
                    ClockSkew = TimeSpan.FromSeconds(30),
                };
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        await WriteProblemAsync(
                            context.HttpContext,
                            StatusCodes.Status401Unauthorized,
                            "Unauthorized",
                            "A valid Supabase access token is required.",
                            includeWwwAuthenticate: true);
                    },
                    OnForbidden = context => WriteProblemAsync(
                        context.HttpContext,
                        StatusCodes.Status403Forbidden,
                        "Forbidden",
                        "You do not have permission to access this resource.",
                        includeWwwAuthenticate: false),
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.Authenticated, policy => policy.RequireAuthenticatedUser())
            .AddPolicy(AuthorizationPolicies.Lawyer, policy =>
                policy.RequireClaim(SupabaseClaimsTransformation.RoleClaimType, "lawyer", "admin", "super_admin"))
            .AddPolicy(AuthorizationPolicies.Admin, policy =>
                policy.RequireClaim(SupabaseClaimsTransformation.RoleClaimType, "admin", "super_admin"))
            .AddPolicy(AuthorizationPolicies.SuperAdmin, policy =>
                policy.RequireClaim(SupabaseClaimsTransformation.RoleClaimType, "super_admin"));

        services.AddScoped<IClaimsTransformation, SupabaseClaimsTransformation>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

        return services;
    }

    private static async Task WriteProblemAsync(
        HttpContext httpContext,
        int statusCode,
        string title,
        string detail,
        bool includeWwwAuthenticate)
    {
        httpContext.Response.StatusCode = statusCode;

        if (includeWwwAuthenticate)
        {
            httpContext.Response.Headers.WWWAuthenticate = "Bearer";
        }

        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();

        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path,
                Extensions =
                {
                    ["requestId"] = httpContext.TraceIdentifier,
                },
            },
        });
    }
}
