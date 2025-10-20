using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class ServicesUpCommand(IBackingServiceOrchestrator orchestrator) : AsyncCommand<ServicesUpCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--compose-path")]
        public string ComposePath { get; init; } = "docker-compose.yml";
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        await orchestrator.UpAsync(settings.ComposePath);
        AnsiConsole.MarkupLine("[green]Backing services started.[/]");
        return 0;
    }
}
