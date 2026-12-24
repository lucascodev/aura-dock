namespace AuraDock.UseCases.Computer.Display;

// Windows counts the steps from the recommended scale of the monitor, which is always zero.
public sealed record DisplayScale(int Smallest, int Current, int Largest)
{
    private static readonly int[] Percents = [100, 125, 150, 175, 200, 225, 250, 300, 350, 400, 450, 500];

    public int Recommended => Percents[Math.Clamp(-Smallest, 0, Percents.Length - 1)];
    public int CurrentPercent => Percents[Math.Clamp(Current - Smallest, 0, Percents.Length - 1)];
    public IReadOnlyList<int> Options => Percents.Take(Math.Clamp(Largest - Smallest + 1, 1, Percents.Length)).ToList();

    public int GetStep(int percent) => Array.IndexOf(Percents, percent) + Smallest;
}
