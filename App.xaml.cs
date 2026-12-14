namespace Sonic1Native;

public partial class App : Application
{
    public App() => InitializeComponent();
    protected override Window CreateWindow(IActivationState? activationState) => new(new GamePage());
}
