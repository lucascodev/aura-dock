using AuraDock.Domain.Files.Renaming;

namespace AuraDock.UseCases.Files.Renaming;

internal static class RequiredName
{
    public static string Read(string text)
    {
        var name = FileName.Clean(text);
        return FileName.IsValid(name) ? name : throw new IOException(T("The name cannot be empty or contain \\ / : * ? \" < > |"));
    }
}
