namespace AuraDock.UseCases.Computer.Pointing;

// Repaints a cursor file: what is white takes the color, and what is black becomes the outline.
public static class CursorTint
{
    private const int DirectorySize = 6;
    private const int EntrySize = 16;
    private const byte PictureSignature = 0x89;
    private const double DarkLimit = 0.35;

    // Null when the file is not a cursor that can be repainted.
    public static byte[]? Apply(byte[] source, (byte Red, byte Green, byte Blue) color)
    {
        if (source.Length < DirectorySize || BitConverter.ToUInt16(source, 2) != 2) return null;
        var file = (byte[])source.Clone();
        var count = BitConverter.ToUInt16(file, 4);
        var kept = 0;
        for (var index = 0; index < count; index++)
        {
            var entry = DirectorySize + index * EntrySize;
            if (entry + EntrySize > file.Length) return null;
            var length = BitConverter.ToInt32(file, entry + 8);
            var offset = BitConverter.ToInt32(file, entry + 12);
            if (offset < 0 || length < 40 || offset > file.Length - length) return null;
            // Compressed pictures are left out, and Windows enlarges the biggest of the others.
            if (file[offset] == PictureSignature || !Repaint(file.AsSpan(offset, length), color)) continue;
            Buffer.BlockCopy(file, entry, file, DirectorySize + kept * EntrySize, EntrySize);
            kept++;
        }
        if (kept == 0) return null;
        BitConverter.TryWriteBytes(file.AsSpan(4), (ushort)kept);
        return file;
    }

    private static bool Repaint(Span<byte> image, (byte Red, byte Green, byte Blue) color)
    {
        var header = BitConverter.ToInt32(image);
        var width = BitConverter.ToInt32(image[4..]);
        // The height counts the picture and its mask.
        var height = BitConverter.ToInt32(image[8..]) / 2;
        var bits = BitConverter.ToUInt16(image[14..]);
        if (header < 40 || width <= 0 || height <= 0) return false;
        if (bits <= 8)
        {
            var used = BitConverter.ToInt32(image[32..]);
            return RepaintPixels(image, header, used > 0 ? used : 1 << bits, 4, color);
        }
        if (bits == 32) return RepaintPixels(image, header, width * height, 4, color);
        if (bits != 24) return false;
        var line = (width * 3 + 3) / 4 * 4;
        for (var row = 0; row < height; row++)
        {
            if (!RepaintPixels(image, header + row * line, width, 3, color)) return false;
        }
        return true;
    }

    private static bool RepaintPixels(Span<byte> image, int start, int count, int size, (byte Red, byte Green, byte Blue) color)
    {
        if (start + (long)count * size > image.Length) return false;
        var brightness = (0.299 * color.Red + 0.587 * color.Green + 0.114 * color.Blue) / 255;
        // A dark pointer needs a light outline to be seen on a dark window.
        var outline = brightness < DarkLimit ? 255 : 0;
        for (var pixel = start; pixel < start + count * size; pixel += size)
        {
            image[pixel] = Mix(image[pixel], color.Blue, outline);
            image[pixel + 1] = Mix(image[pixel + 1], color.Green, outline);
            image[pixel + 2] = Mix(image[pixel + 2], color.Red, outline);
        }
        return true;
    }

    private static byte Mix(byte original, byte color, int outline) => (byte)(outline + (color - outline) * original / 255);
}
