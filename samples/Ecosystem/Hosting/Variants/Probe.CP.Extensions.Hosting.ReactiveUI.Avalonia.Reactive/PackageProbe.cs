using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.Avalonia;
using Avalonia;
using ReactiveMarbles.Extensions.Hosting.Reactive.ReactiveUI;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureDashboard(HostApplicationBuilder builder)
    {
        builder.ConfigureSplatForMicrosoftDependencyResolver();
        builder.ConfigureAvalonia(avalonia =>
        {
            avalonia.UseApplication(typeof(DashboardApplication));
            avalonia.UseWindow(typeof(DashboardWindow));
            avalonia.ConfigureAppBuilder(app => app.UsePlatformDetect());
        });
        builder.UseAvaloniaLifetime(global::Avalonia.Controls.ShutdownMode.OnLastWindowClose);
    }
    public static IHost BuildAndMap(HostApplicationBuilder builder)
    {
        var host = builder.Build();
        host.MapSplatLocator(static services => ArgumentNullException.ThrowIfNull(services));
        return host;
    }

    public static void AddAcquisitionWorker(HostApplicationBuilder builder, IHostedService acquisitionWorker)
    {
        ArgumentNullException.ThrowIfNull(acquisitionWorker);
        builder.Services.AddSingleton(new AcquisitionWorkerHandle(acquisitionWorker));
        builder.Services.AddHostedService(sp => sp.GetRequiredService<AcquisitionWorkerHandle>().Worker);
    }
}
public sealed record AcquisitionWorkerHandle(IHostedService Worker);
public sealed class DashboardApplication : global::Avalonia.Application { }
public sealed class DashboardWindow : global::Avalonia.Controls.Window
{
    public DashboardWindow() { Title = "Acquisition dashboard"; Content = new global::Avalonia.Controls.TextBlock { Text = "Host-owned acquisition service" }; }
}

