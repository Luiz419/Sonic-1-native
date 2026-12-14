using Microsoft.Maui.Graphics;
using Sonic1Native.Engine;

namespace Sonic1Native;

public sealed class GamePage : ContentPage
{
    private readonly Label _status;
    private readonly GraphicsView _view;

    public GamePage()
    {
        Title = "Sonic 1 Native";
        BackgroundColor = Color.FromArgb("#101820");
        _status = new Label { TextColor = Colors.White, FontSize = 13, HorizontalTextAlignment = TextAlignment.Center };
        _view = new GraphicsView { Drawable = new ArtAtlasDrawable(), HorizontalOptions = LayoutOptions.Fill, VerticalOptions = LayoutOptions.Fill };
        Content = new VerticalStackLayout
        {
            Padding = 12,
            Spacing = 8,
            Children =
            {
                new Label { Text = "SONIC 1 NATIVE — ETAPA 1", TextColor = Colors.White, FontSize = 18, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center },
                _status,
                _view,
                new Label { Text = "Diagnóstico da arte original 4bpp · ainda não é a tela jogável", TextColor = Colors.LightGray, FontSize = 11, HorizontalTextAlignment = TextAlignment.Center }
            }
        };
        _ = LoadArtAsync();
    }

    private async Task LoadArtAsync()
    {
        try
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("Sonic.unc");
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory);
            var raw = memory.ToArray();
            var pixels = MegaDriveTileDecoder.Decode(raw);
            ((ArtAtlasDrawable)_view.Drawable!).SetPixels(pixels, raw.Length / MegaDriveTileDecoder.TileBytes);
            _status.Text = $"Sonic.unc carregado: {raw.Length:N0} bytes · {raw.Length / 32:N0} tiles 8×8 · decodificação 4bpp OK";
            _view.Invalidate();
        }
        catch (Exception ex)
        {
            _status.Text = "Falha ao carregar arte: " + ex.Message;
        }
    }
}

internal sealed class ArtAtlasDrawable : IDrawable
{
    private byte[] _pixels = Array.Empty<byte>();
    private int _tileCount;
    private static readonly Color[] Palette =
    {
        Colors.Transparent, Color.FromArgb("#FFFFFF"), Color.FromArgb("#00A8F0"), Color.FromArgb("#0050A0"),
        Color.FromArgb("#F8D848"), Color.FromArgb("#E84030"), Color.FromArgb("#40C060"), Color.FromArgb("#8040C0"),
        Color.FromArgb("#202020"), Color.FromArgb("#909090"), Color.FromArgb("#F0A0A0"), Color.FromArgb("#A06030"),
        Color.FromArgb("#70D8F8"), Color.FromArgb("#F8F080"), Color.FromArgb("#40A080"), Color.FromArgb("#F0F0F0")
    };

    public void SetPixels(byte[] pixels, int tileCount) { _pixels = pixels; _tileCount = tileCount; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Color.FromArgb("#182A38");
        canvas.FillRectangle(dirtyRect);
        if (_tileCount == 0) return;
        const int columns = 16;
        float scale = Math.Min(dirtyRect.Width / (columns * 8f), dirtyRect.Height / (Math.Max(1, (int)Math.Ceiling(_tileCount / (double)columns)) * 8f));
        scale = Math.Max(1, Math.Min(scale, 3));
        float tileDraw = 8 * scale;
        float startX = (dirtyRect.Width - columns * tileDraw) / 2;
        float startY = 8;
        for (int tile = 0; tile < _tileCount; tile++)
        {
            int tx = tile % columns, ty = tile / columns;
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                byte color = _pixels[tile * 64 + y * 8 + x];
                if (color == 0) continue;
                canvas.FillColor = Palette[color & 15];
                canvas.FillRectangle(startX + (tx * 8 + x) * scale, startY + (ty * 8 + y) * scale, scale, scale);
            }
        }
    }
}
