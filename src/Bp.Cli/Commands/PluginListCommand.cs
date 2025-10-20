using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class PluginListCommand(IPluginRegistry registry) : AsyncCommand<PluginListCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--manifest")]
        public string ManifestPath { get; init; } = "plugins.json";
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        var plugins = await registry.ListAsync(settings.ManifestPath);
        if (plugins.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No plugins registered.[/]");
            return 0;
        }

        var table = new Table().AddColumn("Name").AddColumn("Template");
        foreach (var plugin in plugins)
        {
            table.AddRow(plugin.Name, plugin.TemplatePath);
        }

        AnsiConsole.Write(table);
        return 0;
    }
}
