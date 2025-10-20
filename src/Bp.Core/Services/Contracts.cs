namespace Bp.Core.Services;

public interface IBackingServiceOrchestrator
{
    Task UpAsync(string composePath);
    Task DownAsync(string composePath);
}

public interface ITestExecutor
{
    Task<TestResult> RunAsync(TestRequest request);
}

public interface IBenchmarkRunner
{
    Task<string> RunAsync(BenchmarkRequest request);
}

public interface ITelemetryToggle
{
    Task EnableAsync(string projectPath);
    Task DisableAsync(string projectPath);
}

public interface IPluginRegistry
{
    Task AddAsync(PluginRegistration registration);
    Task<IReadOnlyList<PluginDescriptor>> ListAsync(string manifestPath);
    Task<bool> RemoveAsync(string manifestPath, string name);
}

public sealed record TestRequest(string? Filter, bool Integration);
public sealed record TestResult(bool Success, string Message);

public sealed record BenchmarkRequest(string Duration, int VirtualUsers, string ReportPath);

public sealed record PluginRegistration(string ManifestPath, string Name, string TemplatePath);
public sealed record PluginDescriptor(string Name, string TemplatePath);
