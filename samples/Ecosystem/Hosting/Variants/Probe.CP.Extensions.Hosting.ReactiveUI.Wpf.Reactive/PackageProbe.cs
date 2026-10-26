using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.Wpf;
using ReactiveMarbles.Extensions.Hosting.Reactive.ReactiveUI;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureDashboard(HostApplicationBuilder builder)
    {
        builder.ConfigureSplatForMicrosoftDependencyResolver();
        builder.ConfigureWpf(wpf =>
        {
            wpf.UseApplication(typeof(System.Windows.Application));
            wpf.UseWindow(typeof(DashboardWindow));
        });
        builder.UseWpfLifetime(System.Windows.ShutdownMode.OnLastWindowClose);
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
public sealed class DashboardWindow : System.Windows.Window
{
    public DashboardWindow() { Title = "Acquisition dashboard"; Content = "Host-owned acquisition service"; Width = 640; Height = 360; }
}

