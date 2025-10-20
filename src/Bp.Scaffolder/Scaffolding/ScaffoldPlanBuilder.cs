using Bp.Core.Init;
using Microsoft.Extensions.Logging;

namespace Bp.Scaffolder.Scaffolding;

public sealed class ScaffoldPlanBuilder(ILogger<ScaffoldPlanBuilder> logger)
{
    public ScaffoldPlan Build(InitRequest request)
    {
        var targetDirectory = Path.GetFullPath(request.Name);
        logger.LogInformation("Scaffold plan target directory {Directory}", targetDirectory);

        if (Directory.Exists(targetDirectory) && !request.Force)
        {
            throw new InvalidOperationException($"Target directory '{targetDirectory}' already exists. Pass --force to overwrite.");
        }

        return new ScaffoldPlan(
            targetDirectory,
            ApiProjectName: request.Name,
            IncludeRedis: request.WithRedis,
            IncludeRabbitMq: request.WithRabbit);
    }
}
