using Android.App;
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
    private GameSurface? _game;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window?.AddFlags(WindowManagerFlags.Fullscreen | WindowManagerFlags.KeepScreenOn);

        _game = new GameSurface(this);
        var root = new FrameLayout(this);
        root.AddView(_game, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent));

        var controls = new LinearLayout(this)
        {
            Orientation = Orientation.Horizontal,
            Gravity = GravityFlags.Bottom | GravityFlags.CenterHorizontal
        };
        controls.SetPadding(24, 12, 24, 24);

        AddControl(controls, "◀", () => _game.SetInput(GameInput.Left, true),
            () => _game.SetInput(GameInput.Left, false));
        AddControl(controls, "▶", () => _game.SetInput(GameInput.Right, true),
            () => _game.SetInput(GameInput.Right, false));
        AddControl(controls, "A", () => _game.SetInput(GameInput.Jump, true),
            () => _game.SetInput(GameInput.Jump, false));

        var overlay = new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent,
            ViewGroup.LayoutParams.WrapContent,
            GravityFlags.Bottom | GravityFlags.CenterHorizontal);
        root.AddView(controls, overlay);
        SetContentView(root);
    }

    private void AddControl(LinearLayout parent, string label, Action down, Action up)
    {
        var button = new Button(this) { Text = label };
        button.SetAlpha(0.78f);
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

    private sealed class TouchButtonListener(Action down, Action up) : Java.Lang.Object, View.IOnTouchListener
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
