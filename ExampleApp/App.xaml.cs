using ExampleApp.Services;

namespace ExampleApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // Callbacks that don't depend on the configuration; the SDK keeps pushes and logs until they're registered.
        ExampleSdk.RegisterGlobalCallbacks();
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(new AppShell());
}
