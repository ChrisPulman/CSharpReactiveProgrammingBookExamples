using System.Reflection;
using System.Windows;
using ReactiveUI;


using ReactiveUI.Builder;
using Splat;

namespace BookListings.ReactiveExamples;

public sealed class AppBootstrapper : ReactiveObject, IScreen
{
    public RoutingState Router { get; } = new();
}
public partial class App : Application
{
    public static void ConfigureReactiveUI()
    {
        RxAppBuilder.CreateReactiveUIBuilder()
            .WithWpf()
            .WithViewsFromAssembly(Assembly.GetExecutingAssembly())
            .WithRegistration(locator => locator.RegisterLazySingleton<IScreen>(() => new AppBootstrapper()))
            .BuildApp();
    }
    protected override void OnStartup(StartupEventArgs e)
    {
        ConfigureReactiveUI();
        base.OnStartup(e);
    }
}

