using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class TelemetryEnableCommand(ITelemetryToggle toggle) : AsyncCommand<TelemetryEnableCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--project-path")]
        public string ProjectPath { get; init; } = ".";
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        await toggle.EnableAsync(settings.ProjectPath);
        AnsiConsole.MarkupLine("[green]Telemetry enabled.[/]");
        return 0;
    }
}
