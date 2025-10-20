namespace Bp.Scaffolder.Scaffolding;

internal sealed record TemplateManifest(
    string Source,
    string Destination,
    bool Optional = false);
