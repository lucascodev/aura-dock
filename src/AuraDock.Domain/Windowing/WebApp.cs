namespace AuraDock.Domain.Windowing;

// A site installed as an app. Its windows belong to the process of the browser, and only this identity tells them apart.
public sealed record WebApp(string Id, string Name)
{
    private const string AppsFolder = @"shell:AppsFolder\";
    private const string Mark = "._crx_";

    public string Target => AppsFolder + Id;

    public static bool IsId(string id) => id.Contains(Mark, StringComparison.OrdinalIgnoreCase);

    // Empty when the target is not a site installed as an app.
    public static string GetId(string target) =>
        target.StartsWith(AppsFolder, StringComparison.OrdinalIgnoreCase) && IsId(target) ? target[AppsFolder.Length..] : "";
}
