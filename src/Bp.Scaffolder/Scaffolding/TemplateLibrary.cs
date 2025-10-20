using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bp.Scaffolder.Scaffolding;

internal sealed class TemplateLibrary
{
    private readonly Assembly _assembly;
    private readonly string _rootNamespace;

    private TemplateLibrary(Assembly assembly, string rootNamespace)
    {
        _assembly = assembly;
        _rootNamespace = rootNamespace;
    }

    public static TemplateLibrary FromEmbedded()
    {
        var assembly = typeof(TemplateLibrary).Assembly;
        var rootNamespace = assembly.GetName().Name ?? throw new InvalidOperationException("Assembly name not found");
        return new TemplateLibrary(assembly, rootNamespace);
    }

    public IReadOnlyList<TemplateManifest> LoadManifest(string name)
    {
        var resourceName = $"{_rootNamespace}.Templates.{name}.manifest.json";
        using var stream = _assembly.GetManifestResourceStream(resourceName) ?? throw new FileNotFoundException($"Template manifest '{name}' not found", resourceName);
        using var reader = new StreamReader(stream);
        var json = reader.ReadToEnd();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        try
        {
            var manifest = JsonSerializer.Deserialize<List<TemplateManifest>>(json, options);
            if (manifest is null)
            {
                throw new InvalidOperationException($"Manifest '{name}' is invalid.");
            }

            return manifest;
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Failed to parse template manifest '{name}'. Raw content: {json}", ex);
        }
    }

    public Stream OpenTemplate(string templateName, string relative)
    {
        var normalized = relative
            .Replace('/', '.')
            .Replace('\\', '.');

        var resourceName = $"{_rootNamespace}.Templates.{templateName}.{normalized}";
        return _assembly.GetManifestResourceStream(resourceName) ?? throw new FileNotFoundException($"Template '{templateName}/{relative}' not found", resourceName);
    }
}
