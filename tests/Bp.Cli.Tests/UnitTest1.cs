using Bp.Core.Init;
using Bp.Scaffolder;
using Bp.Scaffolder.Scaffolding;
using Microsoft.Extensions.Logging.Abstractions;

namespace Bp.Cli.Tests;

public class UnitTest1
{
    [Fact]
    public async Task InitScaffolder_Generates_Project()
    {
        var projectName = "sample-service";
        var tempRoot = Path.Combine(Path.GetTempPath(), "bp-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        var originalDirectory = Environment.CurrentDirectory;
        Environment.CurrentDirectory = tempRoot;

        try
        {
            var scaffolder = new InitScaffolder(NullLogger<InitScaffolder>.Instance, NullLogger<ScaffoldPlanBuilder>.Instance);
            await scaffolder.ScaffoldAsync(new InitRequest(projectName, WithRedis: false, WithRabbit: false, Force: true));

            var solutionPath = Path.Combine(tempRoot, projectName, $"{projectName}.sln");
            var apiProjectPath = Path.Combine(tempRoot, projectName, "src", projectName, $"{projectName}.csproj");

            Assert.True(File.Exists(solutionPath), "Solution file should be generated.");
            Assert.True(File.Exists(apiProjectPath), "API project file should be generated.");
        }
        finally
        {
            Environment.CurrentDirectory = originalDirectory;
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, recursive: true);
            }
        }
    }
}
