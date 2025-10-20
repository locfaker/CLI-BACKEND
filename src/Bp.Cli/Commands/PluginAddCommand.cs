using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class PluginAddCommand(IPluginRegistry registry) : AsyncCommand<PluginAddCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<NAME>")]
        public string Name { get; init; } = string.Empty;

        [CommandOption("--manifest")]
        public string ManifestPath { get; init; } = "plugins.json";

        [CommandOption("--template")]
        public string TemplatePath { get; init; } = string.Empty;

        public override ValidationResult Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return ValidationResult.Error("Plugin name is required.");
            }

            if (string.IsNullOrWhiteSpace(TemplatePath))
            {
                return ValidationResult.Error("Template path is required.");
            }

            return ValidationResult.Success();
        }
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        await registry.AddAsync(new PluginRegistration(settings.ManifestPath, settings.Name, settings.TemplatePath));
        AnsiConsole.MarkupLineInterpolated($"[green]Plugin {settings.Name} registered.[/]");
        return 0;
    }
}
