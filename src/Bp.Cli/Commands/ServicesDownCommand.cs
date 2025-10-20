using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class ServicesDownCommand(IBackingServiceOrchestrator orchestrator) : AsyncCommand<ServicesDownCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--compose-path")]
        public string ComposePath { get; init; } = "docker-compose.yml";
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        await orchestrator.DownAsync(settings.ComposePath);
        AnsiConsole.MarkupLine("[yellow]Backing services stopped.[/]");
        return 0;
    }
}
