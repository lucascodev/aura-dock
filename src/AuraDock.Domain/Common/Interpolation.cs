namespace AuraDock.Domain.Common;

public static class Interpolation
{
    // From the first value at 0 to the second one at 1.
    public static double Mix(double first, double second, double amount) => first + ((second - first) * amount);
}
