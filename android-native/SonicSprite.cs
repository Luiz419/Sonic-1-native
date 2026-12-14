using Android.Graphics;

namespace Sonic1Native;

/// <summary>
/// Builds Sonic's standing frame from the original Sonic 1 4bpp tile art
/// and Mega Drive palette supplied by the user's disassembly archive.
/// </summary>
internal static class SonicSprite
{
    private readonly record struct Piece(int X, int Y, int Width, int Height, int FirstTile);

    // MS_Stand from _maps/Sonic.asm in the Sonic 1 disassembly.
    private static readonly Piece[] StandingFrame =
    [
        new(-16, -20, 3, 1, 0),
        new(-16, -12, 4, 2, 3),
        new(-16,   4, 3, 1, 11),
        new( -8,  12, 3, 1, 14)
    ];

    public static Bitmap BuildStandingFrame(byte[] art, byte[] palette)
    {
        if (art.Length < 17 * 32)
            throw new InvalidDataException("Sonic.unc não contém os 17 tiles necessários para o quadro parado.");
        if (palette.Length < 32)
            throw new InvalidDataException("palette/Sonic.bin precisa conter 16 cores.");

        var colors = DecodePalette(palette);
        var bitmap = Bitmap.CreateBitmap(48, 48, Bitmap.Config.Argb8888!);

        foreach (var piece in StandingFrame)
        {
            var tile = piece.FirstTile;
            for (var tileY = 0; tileY < piece.Height; tileY++)
            for (var tileX = 0; tileX < piece.Width; tileX++, tile++)
            {
                var originX = 24 + piece.X + tileX * 8;
                var originY = 24 + piece.Y + tileY * 8;
                DrawTile(bitmap, art, tile, originX, originY, colors);
            }
        }

        return bitmap;
    }

    private static Color[] DecodePalette(byte[] data)
    {
        var colors = new Color[16];
        for (var i = 0; i < colors.Length; i++)
        {
            var word = (data[i * 2] << 8) | data[i * 2 + 1];
            var red = ((word >> 1) & 7) * 255 / 7;
            var green = ((word >> 5) & 7) * 255 / 7;
            var blue = ((word >> 9) & 7) * 255 / 7;
            colors[i] = i == 0 ? new Color(Color.Transparent) : new Color(Color.Argb(255, red, green, blue));
        }
        return colors;
    }

    private static void DrawTile(Bitmap target, byte[] art, int tile, int x, int y, Color[] colors)
    {
        var start = checked(tile * 32);
        if (start < 0 || start + 32 > art.Length)
            throw new InvalidDataException($"Tile Sonic inválido: {tile}.");

        for (var row = 0; row < 8; row++)
        for (var column = 0; column < 8; column++)
        {
            // Mega Drive 4bpp tiles are planar: four bytes per scanline,
            // one bitplane per byte (not two packed pixels per byte).
            var bit = 7 - column;
            var colorIndex = 0;
            for (var plane = 0; plane < 4; plane++)
            {
                var planeByte = art[start + row * 4 + plane];
                colorIndex |= ((planeByte >> bit) & 1) << plane;
            }
            if (colorIndex == 0)
                continue;

            var px = x + column;
            var py = y + row;
            if ((uint)px < (uint)target.Width && (uint)py < (uint)target.Height)
                target.SetPixel(px, py, colors[colorIndex]);
        }
    }
}
