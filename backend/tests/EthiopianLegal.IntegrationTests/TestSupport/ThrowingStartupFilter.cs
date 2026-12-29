using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace EthiopianLegal.IntegrationTests.TestSupport;

/// <summary>
/// Inserts a middleware at the end of the pipeline that always throws.
/// The global exception handler sits upstream, so this exercises the real error path
/// without adding test endpoints to the production API.
/// </summary>
public sealed class ThrowingStartupFilter(Exception exception) : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        next(app);

        app.Use((HttpContext _, RequestDelegate _) => throw exception);
    };
}
