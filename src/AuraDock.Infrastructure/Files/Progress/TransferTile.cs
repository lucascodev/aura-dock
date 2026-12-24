using System.Globalization;
using System.Text.RegularExpressions;
using AuraDock.UseCases.Files.Progress;

namespace AuraDock.Infrastructure.Files.Progress;

// What one transfer shows in the window of Windows, as pairs of part and text, in the order of the screen.
public sealed partial class TransferTile(string id, IReadOnlyList<(string Part, string Text)> parts)
{
    public string Id { get; } = id;

    // Changes when the transfer is paused, because the same button continues it.
    public string PauseText => Find(TransferParts.PauseButton);

    // Questions and errors take the place of the button.
    public bool IsOnlyProgress => parts.Any(part => part.Part == TransferParts.PauseButton);

    public RunningTransfer Describe(bool isPaused) => new(
        Id,
        // The sentence is divided in pieces, whose order depends on the language.
        string.Concat(parts.TakeWhile(part => part.Part != TransferParts.PauseButton).Select(part => part.Text)).Trim(),
        ReadFraction(Find(TransferParts.Summary)),
        Find(TransferParts.ItemName),
        Find(TransferParts.TimeLeft),
        Find(TransferParts.ItemsLeft),
        isPaused);

    private string Find(string name) => parts.FirstOrDefault(part => part.Part == name).Text ?? "";

    // Some languages write the sign before the number.
    private static double? ReadFraction(string summary) =>
        Percentage().Match(summary) is { Success: true } match ? Math.Clamp(int.Parse(match.Value, CultureInfo.InvariantCulture) / 100d, 0, 1) : null;

    [GeneratedRegex(@"[0-9]{1,3}(?=\s*%)|(?<=%\s*)[0-9]{1,3}")]
    private static partial Regex Percentage();
}
