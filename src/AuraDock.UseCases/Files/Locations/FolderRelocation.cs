namespace AuraDock.UseCases.Files.Locations;

public static class FolderRelocation
{
    public static string? FindProblem(string current, string target, string home, IEnumerable<string> others)
    {
        var wanted = Normalize(target);
        if (wanted.Length <= 2) return "Escolha uma pasta, não o disco inteiro.";
        if (IsSame(wanted, current)) return "Esta já é a pasta usada.";
        if (IsSame(wanted, home) || IsInside(home, wanted)) return "Esta pasta guarda todo o seu usuário. Escolha ou crie outra.";
        if (IsInside(wanted, current)) return "A pasta nova não pode ficar dentro da atual.";
        return others.Any(other => IsSame(wanted, other)) ? "Esta pasta já é usada para outro tipo de arquivo." : null;
    }

    private static string Normalize(string path) => path.Trim().TrimEnd('\\', '/');

    private static bool IsSame(string first, string second) => Normalize(first).Equals(Normalize(second), StringComparison.OrdinalIgnoreCase);

    private static bool IsInside(string path, string folder) => Normalize(path).StartsWith(Normalize(folder) + "\\", StringComparison.OrdinalIgnoreCase);
}
