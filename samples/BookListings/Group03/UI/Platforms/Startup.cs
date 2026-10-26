using System.Windows;
using ReactiveUI.Builder;

namespace BookListings.Group03.Platforms;

public sealed class App : Application
{
    public bool StartupConfigured { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        RxAppBuilder.CreateReactiveUIBuilder()
            .WithWpf()
            .WithViewsFromAssembly(typeof(App).Assembly)
            .BuildApp();
        StartupConfigured = true;
    }
}
