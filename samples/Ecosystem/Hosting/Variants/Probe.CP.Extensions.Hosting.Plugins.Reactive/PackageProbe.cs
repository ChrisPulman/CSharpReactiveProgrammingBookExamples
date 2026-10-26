using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.Reactive.Plugins;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static IHost BuildReportHost(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.ConfigurePlugin(new ReportPlugin());
        return builder.Build();
    }
    public static void ConfigureReportPlugin(HostApplicationBuilder builder) => builder.ConfigurePlugin(new ReportPlugin());
    public static void ConfigureExternalReports(HostApplicationBuilder builder, string pluginDirectory)
    {
        builder.ConfigurePlugins(plugins =>
        {
            ArgumentNullException.ThrowIfNull(plugins);
            plugins.AddScanDirectories(pluginDirectory);
            plugins.IncludePlugins("*.ReportPlugin.dll");
            plugins.RequirePlugins();
        });
    }

    public static void AddAcquisitionWorker(HostApplicationBuilder builder, IHostedService acquisitionWorker)
    {
        ArgumentNullException.ThrowIfNull(acquisitionWorker);
        builder.Services.AddSingleton(new AcquisitionWorkerHandle(acquisitionWorker));
        builder.Services.AddHostedService(sp => sp.GetRequiredService<AcquisitionWorkerHandle>().Worker);
    }
}
public sealed record AcquisitionWorkerHandle(IHostedService Worker);
public sealed record ReportSettings(string OutputDirectory);
public sealed class ReportPlugin : IPlugin
{
    public void ConfigureHost(object context, IServiceCollection services) =>
        services.AddSingleton(new ReportSettings(Path.Combine(AppContext.BaseDirectory, "reports")));
}

