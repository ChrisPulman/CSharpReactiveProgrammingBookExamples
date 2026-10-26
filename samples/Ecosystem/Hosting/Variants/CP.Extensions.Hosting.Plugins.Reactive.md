# CP.Extensions.Hosting.Plugins.Reactive: register report settings through a concrete composed plugin, or discover report plugins from a supplied deployment directory

Reference version 6.1.1 in the existing project. The public methods in [PackageProbe.cs](Probe.CP.Extensions.Hosting.Plugins.Reactive/PackageProbe.cs) perform the operation; this project is a callable recipe library.

## Standalone

Call the package's Build/Configure/Run method with the inputs described in its signature. Configuration methods run before host.Build(). For returned hosts, use a using statement and await RunAsync(cancellationToken) in the application's entry point. Native startup needs the platform workload and an interactive session; compiling this library does not exercise that startup.

```csharp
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

```

## Combined acquisition service

Create HostApplicationBuilder, perform the configuration above, and call AddAcquisitionWorker(builder, acquisitionWorker) before builder.Build(). Supply your MQTT/PLC BackgroundService as acquisitionWorker. Both registrations resolve the same worker; UI close/service stop cancels its ExecuteAsync token. The worker must release its device subscriptions in StopAsync and remain independent of UI control types. Dispose view subscriptions when their view deactivates. Await host.RunAsync(token), which owns stop and disposal orchestration; do not block the UI dispatcher.

Expected operation: register report settings through a concrete composed plugin, or discover report plugins from a supplied deployment directory. Expected failure/lifetime boundary: RequirePlugins fails when no matching plugin is found; load only trusted deployment assemblies; host disposal owns plugin services.

Source signature evidence: [src/Extensions.Hosting.Plugins/HostBuilderPluginExtensions.cs](https://github.com/reactivemarbles/Extensions.Hosting/blob/239f85519e3d1b21ef5f7eb26b3e61c07caf84e4/src/Extensions.Hosting.Plugins/HostBuilderPluginExtensions.cs). Runtime platform/database/service behavior has not been executed by this recipe library.

