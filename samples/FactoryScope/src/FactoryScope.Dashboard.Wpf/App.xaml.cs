using FactoryScope.Application.Services;
using FactoryScope.Application.ViewModels;
using FactoryScope.Domain.Interfaces;
using FactoryScope.Infrastructure.Messaging;
using FactoryScope.Infrastructure.Services;
using FactoryScope.Infrastructure.Simulation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReactiveUI.Builder;
using ReactiveUI.Primitives.Concurrency;
using System.Windows;

namespace FactoryScope.Dashboard.Wpf;

public partial class App
{
    public static ServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        RxAppBuilder
            .CreateReactiveUIBuilder()
            .WithWpf()
            .BuildApp();

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddLogging(builder => builder.AddConsole());
        serviceCollection.AddSingleton<ISystemClock, SystemClock>();
        serviceCollection.AddSingleton<IDeviceTelemetrySource, SimulatedTelemetrySource>();
        serviceCollection.AddSingleton<ICommandPublisher, ConsoleCommandPublisher>();
        serviceCollection.AddSingleton(provider => new DashboardViewModel(
            provider.GetRequiredService<IDeviceTelemetrySource>(),
            provider.GetRequiredService<ICommandPublisher>(),
            new DispatcherSequencer(Dispatcher)));
        Services = serviceCollection.BuildServiceProvider();
        base.OnStartup(e);
    }
    protected override void OnExit(ExitEventArgs e)
    {
        Services.Dispose();
        base.OnExit(e);
    }
}



