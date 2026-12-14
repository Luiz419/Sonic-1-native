namespace Sonic1Native.Engine;

/// <summary>Decodes raw Mega Drive 4bpp planar tiles (8x8 pixels, 32 bytes each).</summary>
public static class MegaDriveTileDecoder
{
    public const int TileBytes = 32;
    public const int TileWidth = 8;
    public const int TileHeight = 8;

    public static byte[] Decode(ReadOnlySpan<byte> art)
    {
        if (art.Length % TileBytes != 0)
            throw new InvalidDataException($"Raw 4bpp art length {art.Length} is not a multiple of {TileBytes} bytes.");

        var pixels = new byte[(art.Length / TileBytes) * 64];
        for (int tile = 0; tile < art.Length / TileBytes; tile++)
        {
            int source = tile * TileBytes;
            int target = tile * 64;
            for (int y = 0; y < 8; y++)
            for (int pair = 0; pair < 4; pair++)
            {
                // Each row is four bytes: one byte per bitplane.
                int x = pair * 2;
                pixels[target + y * 8 + x] = (byte)(((art[source + y * 4] >> (7-x)) & 1)
                    | (((art[source + y * 4 + 1] >> (7-x)) & 1) << 1)
                    | (((art[source + y * 4 + 2] >> (7-x)) & 1) << 2)
                    | (((art[source + y * 4 + 3] >> (7-x)) & 1) << 3));
                pixels[target + y * 8 + x + 1] = (byte)(((art[source + y * 4] >> (6-x)) & 1)
                    | (((art[source + y * 4 + 1] >> (6-x)) & 1) << 1)
                    | (((art[source + y * 4 + 2] >> (6-x)) & 1) << 2)
                    | (((art[source + y * 4 + 3] >> (6-x)) & 1) << 3));
            }
        }
        return pixels;
    }
}
