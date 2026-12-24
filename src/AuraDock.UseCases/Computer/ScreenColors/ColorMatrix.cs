namespace AuraDock.UseCases.Computer.ScreenColors;

// Five by five, one row for each input color and one column for each output color, as the screen magnifier of Windows expects.
public static class ColorMatrix
{
    private const int Size = 5;
    private const float LostGreen = 0.4f;
    private const float LostBlue = 0.8f;

    // How each kind of color blindness sees red, green and blue (Machado, Oliveira and Fernandes, 2009).
    private static readonly float[] SeenWithoutRed = [0.152286f, 1.052583f, -0.204868f, 0.114503f, 0.786281f, 0.099216f, -0.003882f, -0.048116f, 1.051998f];
    private static readonly float[] SeenWithoutGreen = [0.367322f, 0.860646f, -0.227968f, 0.280085f, 0.672501f, 0.047413f, -0.011820f, 0.042940f, 0.968881f];
    private static readonly float[] SeenWithoutBlue = [1.255528f, -0.076749f, -0.178779f, -0.078411f, 0.930809f, 0.147602f, 0.004733f, 0.691367f, 0.303900f];

    // Where the color that is not seen is added, so that it becomes visible.
    private static readonly float[] MoveFromRed = [0, 0, 0, 0.7f, 1, 0, 0.7f, 0, 1];
    private static readonly float[] MoveFromBlue = [1, 0, 0.7f, 0, 1, 0.7f, 0, 0, 0];

    // Null means that the colors stay as they are.
    public static float[]? Create(ColorFilter filter, int warmth)
    {
        if (filter == ColorFilter.None && warmth <= 0) return null;
        return Multiply(CreateFilter(filter), CreateWarmth(warmth));
    }

    private static float[] CreateFilter(ColorFilter filter) => filter switch
    {
        ColorFilter.Grayscale => Grayscale(),
        ColorFilter.Inverted => Inverted(),
        ColorFilter.GrayscaleInverted => Multiply(Grayscale(), Inverted()),
        ColorFilter.WeakRed => Compensate(SeenWithoutRed, MoveFromRed),
        ColorFilter.WeakGreen => Compensate(SeenWithoutGreen, MoveFromRed),
        ColorFilter.WeakBlue => Compensate(SeenWithoutBlue, MoveFromBlue),
        _ => Diagonal(1, 1, 1)
    };

    private static float[] CreateWarmth(int warmth)
    {
        var amount = Math.Clamp(warmth, 0, 100) / 100f;
        return Diagonal(1, 1 - LostGreen * amount, 1 - LostBlue * amount);
    }

    private static float[] Grayscale() =>
    [
        0.299f, 0.299f, 0.299f, 0, 0,
        0.587f, 0.587f, 0.587f, 0, 0,
        0.114f, 0.114f, 0.114f, 0, 0,
        0, 0, 0, 1, 0,
        0, 0, 0, 0, 1
    ];

    private static float[] Inverted()
    {
        var matrix = Diagonal(-1, -1, -1);
        for (var output = 0; output < 3; output++) matrix[4 * Size + output] = 1;
        return matrix;
    }

    private static float[] Diagonal(float red, float green, float blue) =>
    [
        red, 0, 0, 0, 0,
        0, green, 0, 0, 0,
        0, 0, blue, 0, 0,
        0, 0, 0, 1, 0,
        0, 0, 0, 0, 1
    ];

    private static float[] Compensate(float[] seen, float[] move)
    {
        var matrix = Diagonal(1, 1, 1);
        for (var output = 0; output < 3; output++)
        {
            for (var input = 0; input < 3; input++)
            {
                for (var lost = 0; lost < 3; lost++) matrix[input * Size + output] += move[output * 3 + lost] * ((lost == input ? 1 : 0) - seen[lost * 3 + input]);
            }
        }
        return matrix;
    }

    private static float[] Multiply(float[] first, float[] second)
    {
        var result = new float[Size * Size];
        for (var row = 0; row < Size; row++)
        {
            for (var column = 0; column < Size; column++)
            {
                for (var step = 0; step < Size; step++) result[row * Size + column] += first[row * Size + step] * second[step * Size + column];
            }
        }
        return result;
    }
}
