using System.IO.Compression;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;

namespace Sonic1Native;

[Activity(
    Label = "Sonic 1 Native",
    MainLauncher = true,
    Exported = true,
    ScreenOrientation = ScreenOrientation.Landscape,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize)]
public sealed class MainActivity : Activity
{
    private const int SonicArchiveRequest = 4101;
    private GameSurface? _game;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window?.AddFlags(WindowManagerFlags.Fullscreen | WindowManagerFlags.KeepScreenOn);

        var game = new GameSurface(this);
        _game = game;

        var root = new FrameLayout(this);
        root.AddView(game, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent));

        var controls = new LinearLayout(this)
        {
            Orientation = Orientation.Horizontal
        };
        controls.SetPadding(24, 12, 24, 24);

        AddControl(controls, "◀",
            () => game.SetInput(GameInput.Left, true),
            () => game.SetInput(GameInput.Left, false));
        AddControl(controls, "▶",
            () => game.SetInput(GameInput.Right, true),
            () => game.SetInput(GameInput.Right, false));
        AddControl(controls, "A",
            () => game.SetInput(GameInput.Jump, true),
            () => game.SetInput(GameInput.Jump, false));

        var controlsLayout = new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent,
            ViewGroup.LayoutParams.WrapContent,
            GravityFlags.Bottom | GravityFlags.CenterHorizontal);
        root.AddView(controls, controlsLayout);

        var importButton = new Button(this)
        {
            Text = "IMPORTAR SONIC 1",
            Alpha = 0.9f
        };
        importButton.Click += (_, _) => OpenSonicArchive();
        var importLayout = new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent,
            ViewGroup.LayoutParams.WrapContent,
            GravityFlags.Top | GravityFlags.Right);
        importLayout.SetMargins(0, 12, 12, 0);
        root.AddView(importButton, importLayout);

        SetContentView(root);
        LoadPreviouslyImportedAssets(game);
    }

    private void OpenSonicArchive()
    {
        var intent = new Intent(Intent.ActionOpenDocument);
        intent.AddCategory(Intent.CategoryOpenable);
        intent.SetType("application/zip");
        StartActivityForResult(intent, SonicArchiveRequest);
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
        if (requestCode != SonicArchiveRequest || resultCode != Result.Ok || data?.Data is null)
            return;

        try
        {
            using var input = ContentResolver?.OpenInputStream(data.Data);
            if (input is null)
                throw new IOException("Não foi possível abrir o ZIP selecionado.");

            using var archive = new ZipArchive(input, ZipArchiveMode.Read);
            var art = ReadArchiveEntry(archive, "/artunc/Sonic.unc");
            var palette = ReadArchiveEntry(archive, "/palette/Sonic.bin");

            var folder = FilesDir?.AbsolutePath
                ?? throw new IOException("Pasta privada do aplicativo indisponível.");
            File.WriteAllBytes(Path.Combine(folder, "Sonic.unc"), art);
            File.WriteAllBytes(Path.Combine(folder, "Sonic.bin"), palette);

            _game?.SetSonicAssets(art, palette);
            Toast.MakeText(this, "Gráficos originais do Sonic 1 importados!", ToastLength.Long)?.Show();
        }
        catch (Exception ex)
        {
            Toast.MakeText(this, $"Falha ao importar: {ex.Message}", ToastLength.Long)?.Show();
        }
    }

    private static byte[] ReadArchiveEntry(ZipArchive archive, string suffix)
    {
        var entry = archive.Entries.FirstOrDefault(item =>
            item.FullName.Replace('\\', '/').EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

        if (entry is null)
            throw new InvalidDataException($"O ZIP não contém o arquivo {suffix}.");

        using var source = entry.Open();
        using var output = new MemoryStream();
        source.CopyTo(output);
        return output.ToArray();
    }

    private void LoadPreviouslyImportedAssets(GameSurface game)
    {
        var folder = FilesDir?.AbsolutePath;
        if (folder is null)
            return;

        var artPath = Path.Combine(folder, "Sonic.unc");
        var palettePath = Path.Combine(folder, "Sonic.bin");
        if (File.Exists(artPath) && File.Exists(palettePath))
            game.SetSonicAssets(File.ReadAllBytes(artPath), File.ReadAllBytes(palettePath));
    }

    private void AddControl(LinearLayout parent, string label, Action down, Action up)
    {
        var button = new Button(this) { Text = label, Alpha = 0.78f };
        button.SetOnTouchListener(new TouchButtonListener(down, up));

        var lp = new LinearLayout.LayoutParams(112, 88);
        lp.SetMargins(10, 0, 10, 0);
        parent.AddView(button, lp);
    }

    protected override void OnPause()
    {
        _game?.OnPause();
        base.OnPause();
    }

    protected override void OnResume()
    {
        base.OnResume();
        _game?.OnResume();
    }

    private sealed class TouchButtonListener(Action down, Action up)
        : Java.Lang.Object, View.IOnTouchListener
    {
        public bool OnTouch(View? view, MotionEvent? e)
        {
            if (e is null) return false;

            if (e.Action == MotionEventActions.Down)
            {
                down();
                return true;
            }

            if (e.Action is MotionEventActions.Up or MotionEventActions.Cancel)
            {
                up();
                return true;
            }

            return true;
        }
    }
}
