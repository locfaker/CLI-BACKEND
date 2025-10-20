using Microsoft.Extensions.Logging;
using Bp.Core.Utilities;

namespace Bp.Core.Services;

public sealed class BackingServiceOrchestrator(ILogger<BackingServiceOrchestrator> logger) : IBackingServiceOrchestrator
{
    public Task DownAsync(string composePath)
    {
        logger.LogInformation("Stopping services defined in {ComposePath}", composePath);
        return ExecuteDockerAsync("compose", "-f", composePath, "down");
    }

    public Task UpAsync(string composePath)
    {
        logger.LogInformation("Starting services defined in {ComposePath}", composePath);
        return ExecuteDockerAsync("compose", "-f", composePath, "up", "-d");
    }

    private static Task ExecuteDockerAsync(params string[] args)
    {
        return ProcessRunner.RunAsync("docker", string.Join(' ', args));
    }
}

public sealed class TestExecutor(ILogger<TestExecutor> logger) : ITestExecutor
{
    public async Task<TestResult> RunAsync(TestRequest request)
    {
        var args = new List<string> { "test" };
        if (!string.IsNullOrWhiteSpace(request.Filter))
        {
            args.Add($"--filter {request.Filter}");
        }

        if (request.Integration)
        {
            args.Add("-c Integration");
        }

        try
        {
            await ProcessRunner.RunAsync("dotnet", string.Join(' ', args));
            return new TestResult(true, string.Empty);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Tests failed");
            return new TestResult(false, ex.Message);
        }
    }

}

public sealed class BenchmarkRunner(ILogger<BenchmarkRunner> logger) : IBenchmarkRunner
{
    public async Task<string> RunAsync(BenchmarkRequest request)
    {
        var reportDirectory = Path.GetFullPath(request.ReportPath);
        Directory.CreateDirectory(reportDirectory);

        var outputFile = Path.Combine(reportDirectory, $"benchmark-{DateTime.UtcNow:yyyyMMddHHmmss}.json");
        var args = $"run benchmark.js --out {outputFile} --duration {request.Duration} --vus {request.VirtualUsers}";

        await ProcessRunner.RunAsync("k6", args);
        logger.LogInformation("Benchmark report created at {Report}", outputFile);
        return outputFile;
    }

}

public sealed class TelemetryToggle(ILogger<TelemetryToggle> logger) : ITelemetryToggle
{
    public Task DisableAsync(string projectPath)
    {
        logger.LogInformation("Telemetry disabled for {Project}", projectPath);
        return Task.CompletedTask;
    }

    public Task EnableAsync(string projectPath)
    {
        logger.LogInformation("Telemetry enabled for {Project}", projectPath);
        return Task.CompletedTask;
    }
}

public sealed class PluginRegistry : IPluginRegistry
{
    public Task AddAsync(PluginRegistration registration)
    {
        var entries = ReadManifest(registration.ManifestPath);
        if (entries.Any(x => string.Equals(x.Name, registration.Name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Plugin already registered.");
        }

        entries.Add(new PluginDescriptor(registration.Name, registration.TemplatePath));
        WriteManifest(registration.ManifestPath, entries);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<PluginDescriptor>> ListAsync(string manifestPath)
    {
        var entries = ReadManifest(manifestPath);
        return Task.FromResult<IReadOnlyList<PluginDescriptor>>(entries);
    }

    public Task<bool> RemoveAsync(string manifestPath, string name)
    {
        var entries = ReadManifest(manifestPath);
        var removed = entries.RemoveAll(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed)
        {
            WriteManifest(manifestPath, entries);
        }

        return Task.FromResult(removed);
    }

    private static List<PluginDescriptor> ReadManifest(string manifestPath)
    {
        if (!File.Exists(manifestPath))
        {
            return new List<PluginDescriptor>();
        }

        var json = File.ReadAllText(manifestPath);
        return string.IsNullOrWhiteSpace(json)
            ? new List<PluginDescriptor>()
            : System.Text.Json.JsonSerializer.Deserialize<List<PluginDescriptor>>(json) ?? new List<PluginDescriptor>();
    }

    private static void WriteManifest(string manifestPath, List<PluginDescriptor> entries)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(entries, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(manifestPath, json);
    }
}
