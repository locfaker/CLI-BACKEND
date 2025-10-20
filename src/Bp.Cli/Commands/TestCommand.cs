using Bp.Core.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Bp.Cli.Commands;

internal sealed class TestCommand(ITestExecutor executor) : AsyncCommand<TestCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--filter")]
        public string? Filter { get; init; }

        [CommandOption("--integration")]
        public bool Integration { get; init; }
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings)
    {
        var result = await executor.RunAsync(new TestRequest(settings.Filter, settings.Integration));
        if (!result.Success)
        {
            AnsiConsole.MarkupLineInterpolated($"[red]Tests failed:[/] {result.Message}");
            return -1;
        }

        AnsiConsole.MarkupLine("[green]Tests passed.[/]");
        return 0;
    }
}
