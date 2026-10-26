using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.Avalonia;
using Avalonia;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureDashboard(HostApplicationBuilder builder)
    {
        builder.ConfigureAvalonia(avalonia =>
        {
            avalonia.UseApplication(typeof(DashboardApplication));
            avalonia.UseWindow(typeof(DashboardWindow));
            avalonia.ConfigureAppBuilder(app => app.UsePlatformDetect());
        });
        builder.UseAvaloniaLifetime(global::Avalonia.Controls.ShutdownMode.OnLastWindowClose);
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

