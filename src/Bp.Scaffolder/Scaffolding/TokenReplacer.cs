using System.Text;

namespace Bp.Scaffolder.Scaffolding;

internal static class TokenReplacer
{
    public static string Replace(string content, IDictionary<string, string> tokens)
    {
        var builder = new StringBuilder(content);
        foreach (var (key, value) in tokens)
        {
            builder.Replace($"{{{{{key}}}}}", value);
        }

        return builder.ToString();
    }
}
