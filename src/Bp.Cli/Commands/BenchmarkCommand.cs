using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class BenchmarkCommand(IBenchmarkRunner runner) : AsyncCommand<BenchmarkCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--duration")]
        public string Duration { get; init; } = "30s";

        [CommandOption("--vus")]
        public int VirtualUsers { get; init; } = 50;

        [CommandOption("--report-path")]
        public string ReportPath { get; init; } = "reports";
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        var request = new BenchmarkRequest(settings.Duration, settings.VirtualUsers, settings.ReportPath);
        var report = await runner.RunAsync(request);
        AnsiConsole.MarkupLineInterpolated($"[green]Benchmark complete.[/] Report: {report}");
        return 0;
    }
}
