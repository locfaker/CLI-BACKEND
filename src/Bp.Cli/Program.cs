using Bp.Cli.Registration;
using Bp.Cli.Commands;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables(prefix: "BP_")
    .Build();

var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(configuration);
services.AddOptions();
services.AddLogging();
ServiceRegistration.Configure(services);

var registrar = new TypeRegistrar(services);
var app = new CommandApp(registrar);

app.Configure(config =>
{
    config.SetApplicationName("bp");
    config.PropagateExceptions();
    config.ValidateExamples();

    config.AddCommand<InitCommand>("init")
        .WithDescription("Scaffold a backend proving-ground solution.")
        .WithExample(new[] { "init", "demo-service", "--with-redis" });

    config.AddBranch("services", branch =>
    {
        branch.AddCommand<ServicesUpCommand>("up")
            .WithDescription("Start backing services defined in docker-compose.");
        branch.AddCommand<ServicesDownCommand>("down")
            .WithDescription("Stop backing services defined in docker-compose.");
    });

    config.AddCommand<TestCommand>("test")
        .WithDescription("Run the solution test suite.");

    config.AddCommand<BenchmarkCommand>("benchmark")
        .WithDescription("Execute load benchmarks against the API.");

    config.AddBranch("telemetry", branch =>
    {
        branch.AddCommand<TelemetryEnableCommand>("enable")
            .WithDescription("Enable telemetry wiring for the generated API.");
        branch.AddCommand<TelemetryDisableCommand>("disable")
            .WithDescription("Disable telemetry wiring for the generated API.");
    });

    config.AddBranch("plugin", branch =>
    {
        branch.AddCommand<PluginAddCommand>("add")
            .WithDescription("Register an additional plugin manifest entry.");
        branch.AddCommand<PluginListCommand>("list")
            .WithDescription("List registered plugins.");
        branch.AddCommand<PluginRemoveCommand>("remove")
            .WithDescription("Remove a plugin by name.");
    });
});

try
{
    return await app.RunAsync(args);
}
catch (Exception ex)
{
    Console.WriteLine(ex);
    return -1;
}
