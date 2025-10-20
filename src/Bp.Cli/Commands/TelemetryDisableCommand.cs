using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class TelemetryDisableCommand(ITelemetryToggle toggle) : AsyncCommand<TelemetryDisableCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--project-path")]
        public string ProjectPath { get; init; } = ".";
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        await toggle.DisableAsync(settings.ProjectPath);
        AnsiConsole.MarkupLine("[yellow]Telemetry disabled.[/]");
        return 0;
    }
}
