using Bp.Core.Init;
using Microsoft.Extensions.Logging;
using Bp.Scaffolder.Scaffolding;

namespace Bp.Scaffolder;

public sealed class InitScaffolder(
    ILogger<InitScaffolder> logger,
    ILogger<ScaffoldPlanBuilder> planLogger) : IInitScaffolder
{
    public async Task ScaffoldAsync(InitRequest request)
    {
        var planBuilder = new ScaffoldPlanBuilder(planLogger);
        var plan = planBuilder.Build(request);

        if (Directory.Exists(plan.SolutionDirectory))
        {
            Directory.Delete(plan.SolutionDirectory, recursive: true);
        }

        Directory.CreateDirectory(plan.SolutionDirectory);

        var templateLibrary = TemplateLibrary.FromEmbedded();
        await ApplyManifestAsync(plan, templateLibrary, "base");

        if (plan.IncludeRedis)
        {
            await ApplyManifestAsync(plan, templateLibrary, "redis");
        }

        if (plan.IncludeRabbitMq)
        {
            await ApplyManifestAsync(plan, templateLibrary, "rabbitmq");
        }

        logger.LogInformation("Scaffold complete at {Directory}", plan.SolutionDirectory);
    }

    private static async Task ApplyManifestAsync(ScaffoldPlan plan, TemplateLibrary templateLibrary, string manifestName)
    {
        var manifest = templateLibrary.LoadManifest(manifestName);
        var tokens = new Dictionary<string, string>
        {
            ["ApiProjectName"] = plan.ApiProjectName
        };

        foreach (var entry in manifest)
        {
            var destinationPath = Path.Combine(plan.SolutionDirectory, TokenReplacer.Replace(entry.Destination, tokens));
            var destinationDirectory = Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrWhiteSpace(destinationDirectory))
            {
                Directory.CreateDirectory(destinationDirectory);
            }

            await using var stream = templateLibrary.OpenTemplate(manifestName, entry.Source);
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();
            content = TokenReplacer.Replace(content, tokens);
            await File.WriteAllTextAsync(destinationPath, content);
        }
    }
}
