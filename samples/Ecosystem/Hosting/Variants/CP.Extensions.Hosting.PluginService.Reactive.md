# CP.Extensions.Hosting.PluginService.Reactive: run a caller-provided collector under Windows Service control or console shutdown signals

Reference version 6.1.1 in the existing project. The public methods in [PackageProbe.cs](Probe.CP.Extensions.Hosting.PluginService.Reactive/PackageProbe.cs) perform the operation; this project is a callable recipe library.

## Standalone

Call the package's Build/Configure/Run method with the inputs described in its signature. Configuration methods run before host.Build(). For returned hosts, use a using statement and await RunAsync(cancellationToken) in the application's entry point. Native startup needs the platform workload and an interactive session; compiling this library does not exercise that startup.

```csharp
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.Reactive.PluginService;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureCollectorService(HostApplicationBuilder builder, bool launchedByServiceManager)
    {
        if (launchedByServiceManager) builder.UseServiceBaseLifetime();
        else builder.UseConsoleLifetime();
    }
    public static async Task RunCollectorAsync(IHostedService collector, bool launchedByServiceManager, CancellationToken token)
    {
        var builder = Host.CreateApplicationBuilder();
        ConfigureCollectorService(builder, launchedByServiceManager);
        AddAcquisitionWorker(builder, collector);
        using var host = builder.Build();
        await host.RunAsync(token).ConfigureAwait(false);
    }

    public static void AddAcquisitionWorker(HostApplicationBuilder builder, IHostedService acquisitionWorker)
    {
        ArgumentNullException.ThrowIfNull(acquisitionWorker);
        builder.Services.AddSingleton(new AcquisitionWorkerHandle(acquisitionWorker));
        builder.Services.AddHostedService(sp => sp.GetRequiredService<AcquisitionWorkerHandle>().Worker);
    }
}
public sealed record AcquisitionWorkerHandle(IHostedService Worker);


```

## Combined acquisition service

Create HostApplicationBuilder, perform the configuration above, and call AddAcquisitionWorker(builder, acquisitionWorker) before builder.Build(). Supply your MQTT/PLC BackgroundService as acquisitionWorker. Both registrations resolve the same worker; UI close/service stop cancels its ExecuteAsync token. The worker must release its device subscriptions in StopAsync and remain independent of UI control types. Dispose view subscriptions when their view deactivates. Await host.RunAsync(token), which owns stop and disposal orchestration; do not block the UI dispatcher.

Expected operation: run a caller-provided collector under Windows Service control or console shutdown signals. Expected failure/lifetime boundary: set the launch mode from the real deployment; ServiceBase requires Windows/SCM; collector stop observes host cancellation.

Source signature evidence: [src/Extensions.Hosting.PluginService/ServiceBaseLifetimeHostExtensions.cs](https://github.com/reactivemarbles/Extensions.Hosting/blob/239f85519e3d1b21ef5f7eb26b3e61c07caf84e4/src/Extensions.Hosting.PluginService/ServiceBaseLifetimeHostExtensions.cs). Runtime platform/database/service behavior has not been executed by this recipe library.

