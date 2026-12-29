using EthiopianLegal.API.Authentication;
using EthiopianLegal.API.Extensions;
using EthiopianLegal.API.Middleware;
using EthiopianLegal.Application;
using EthiopianLegal.Infrastructure;
using EthiopianLegal.Infrastructure.Configuration;
using EthiopianLegal.Infrastructure.Logging;
using EthiopianLegal.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Structured logging first, so startup failures are logged too.
builder.Services.AddStructuredLogging(builder.Configuration);

// Clean Architecture layers.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSupabaseAuthentication(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

// Correlation id first: every log entry and error response carries it.
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseSerilogRequestLogging();
app.UseCors(ServiceCollectionExtensions.FrontendCorsPolicy);
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<UserProvisioningMiddleware>();
app.UseAuthorization();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "Ethiopian Legal Assistance API";
    options.SwaggerEndpoint("/openapi/v1.json", "Ethiopian Legal Assistance API v1");
});

app.MapGet("/health/live", () => Results.Ok(new { status = "healthy" }))
    .WithTags("Health")
    .WithName("Health_Live");

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready"),
    ResponseWriter = WriteHealthReportAsync,
})
    .WithTags("Health")
    .WithName("Health_Ready");

app.MapControllers();

if (builder.Configuration.GetValue<bool>($"{DatabaseOptions.SectionName}:ApplyMigrationsOnStartup"))
{
    await DatabaseMigrationExtensions.ApplyMigrationsAsync(app.Services);
}

await app.RunAsync();

static Task WriteHealthReportAsync(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";

    return context.Response.WriteAsJsonAsync(new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description,
        }),
    });
}

// Exposed so that integration tests can start the real host with WebApplicationFactory.
public partial class Program;
