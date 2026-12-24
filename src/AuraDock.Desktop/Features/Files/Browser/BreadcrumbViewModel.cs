namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed record BreadcrumbViewModel(string Name, string Path, bool IsLast)
{
    public string Separator => IsLast ? "" : "›";
}
