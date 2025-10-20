using Bp.Core.Init;
using Bp.Core.Services;
using Bp.Scaffolder;
using Microsoft.Extensions.DependencyInjection;

namespace Bp.Cli.Registration;

internal static class ServiceRegistration
{
    public static void Configure(IServiceCollection services)
    {
        services.AddSingleton<IInitScaffolder, InitScaffolder>();
        services.AddSingleton<IBackingServiceOrchestrator, BackingServiceOrchestrator>();
        services.AddSingleton<ITestExecutor, TestExecutor>();
        services.AddSingleton<IBenchmarkRunner, BenchmarkRunner>();
        services.AddSingleton<ITelemetryToggle, TelemetryToggle>();
        services.AddSingleton<IPluginRegistry, PluginRegistry>();
    }
}
