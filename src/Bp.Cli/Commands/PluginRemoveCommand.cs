using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class PluginRemoveCommand(IPluginRegistry registry) : AsyncCommand<PluginRemoveCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<NAME>")]
        public string Name { get; init; } = string.Empty;

        [CommandOption("--manifest")]
        public string ManifestPath { get; init; } = "plugins.json";

        public override ValidationResult Validate()
        {
            return string.IsNullOrWhiteSpace(Name)
                ? ValidationResult.Error("Plugin name is required.")
                : ValidationResult.Success();
        }
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        var removed = await registry.RemoveAsync(settings.ManifestPath, settings.Name);
        if (!removed)
        {
            AnsiConsole.MarkupLineInterpolated($"[yellow]Plugin {settings.Name} not found.[/]");
            return -1;
        }

        AnsiConsole.MarkupLineInterpolated($"[green]Plugin {settings.Name} removed.[/]");
        return 0;
    }
}
