namespace Bp.Core.Init;

public record InitRequest(string Name, bool WithRedis, bool WithRabbit, bool Force);

public interface IInitScaffolder
{
    Task ScaffoldAsync(InitRequest request);
}
