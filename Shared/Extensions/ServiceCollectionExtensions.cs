namespace Shared.Extensions;

using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Instrumentation.AspNetCore;

public static class ServiceCollectionExtensions
{
    private const string HealthCheckPath = "/health";

    public static IServiceCollection AddObservability(this IServiceCollection services)
    {
        services.Configure<AspNetCoreTraceInstrumentationOptions>(options =>
        {
            options.Filter = context => !context.Request.Path.StartsWithSegments(HealthCheckPath, StringComparison.OrdinalIgnoreCase);
        });
        return services;
    }
}
