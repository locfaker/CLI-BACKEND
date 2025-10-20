using Bp.Core.Init;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class InitCommand(IInitScaffolder scaffolder) : AsyncCommand<InitCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<NAME>")]
        public string Name { get; init; } = string.Empty;

        [CommandOption("--with-redis")]
        public bool WithRedis { get; init; }

        [CommandOption("--with-rabbit")]
        public bool WithRabbit { get; init; }

        [CommandOption("--force")]
        public bool Force { get; init; }

        public override ValidationResult Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return ValidationResult.Error("Project name is required.");
            }

            return ValidationResult.Success();
        }
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        var request = new InitRequest(settings.Name, settings.WithRedis, settings.WithRabbit, settings.Force);
        await scaffolder.ScaffoldAsync(request);
        AnsiConsole.MarkupLine($"[green]Scaffolded[/] {settings.Name}");
        return 0;
    }
}
