using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.Maui;
using ReactiveMarbles.Extensions.Hosting.Reactive.ReactiveUI;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureDashboard<TApplication>(HostApplicationBuilder builder,
        Func<IServiceProvider, TApplication> applicationFactory)
        where TApplication : Microsoft.Maui.Controls.Application
    {
        builder.ConfigureSplatForMicrosoftDependencyResolver();
        builder.ConfigureMaui(maui =>
        {
            maui.UseMauiApp(applicationFactory);
            maui.AddSingletonPage(typeof(DashboardPage));
        });
        builder.UseMauiLifetime();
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
public sealed class DashboardPage : Microsoft.Maui.Controls.ContentPage
{
    public DashboardPage() { Title = "Acquisition dashboard"; Content = new Microsoft.Maui.Controls.Label { Text = "Host-owned acquisition service" }; }
}

