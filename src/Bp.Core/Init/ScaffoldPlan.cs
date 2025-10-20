namespace Bp.Core.Init;

public sealed record ScaffoldPlan(
    string SolutionDirectory,
    string ApiProjectName,
    bool IncludeRedis,
    bool IncludeRabbitMq);
