# CP.Extensions.Hosting.ReactiveUI.WinForms.Reactive: initialize the matching ReactiveUI/Splat resolver, then register a WinForms form and connect its message loop to the host lifetime

Reference version 6.1.1 in the existing project. The public methods in [PackageProbe.cs](Probe.CP.Extensions.Hosting.ReactiveUI.WinForms.Reactive/PackageProbe.cs) perform the operation; this project is a callable recipe library.

## Standalone

Call the package's Build/Configure/Run method with the inputs described in its signature. Configuration methods run before host.Build(). For returned hosts, use a using statement and await RunAsync(cancellationToken) in the application's entry point. Native startup needs the platform workload and an interactive session; compiling this library does not exercise that startup.

```csharp
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.WinForms;
using ReactiveMarbles.Extensions.Hosting.Reactive.ReactiveUI;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureDashboard(HostApplicationBuilder builder)
    {
        builder.ConfigureSplatForMicrosoftDependencyResolver();
        builder.ConfigureWinForms(typeof(DashboardForm), context => context.IsLifetimeLinked = true);
        builder.UseWinFormsLifetime();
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
public sealed class DashboardForm : System.Windows.Forms.Form
{
    public DashboardForm() { Text = "Acquisition dashboard"; Controls.Add(new System.Windows.Forms.Label { Text = "Host-owned acquisition service", AutoSize = true }); }
}

```

## Combined acquisition service

Create HostApplicationBuilder, perform the configuration above, and call AddAcquisitionWorker(builder, acquisitionWorker) before builder.Build(). Supply your MQTT/PLC BackgroundService as acquisitionWorker. Both registrations resolve the same worker; UI close/service stop cancels its ExecuteAsync token. The worker must release its device subscriptions in StopAsync and remain independent of UI control types. Dispose view subscriptions when their view deactivates. Await host.RunAsync(token), which owns stop and disposal orchestration; do not block the UI dispatcher.

Expected operation: initialize the matching ReactiveUI/Splat resolver, then register a WinForms form and connect its message loop to the host lifetime. Expected failure/lifetime boundary: run on Windows with the WinForms message loop; closing the linked UI requests host stop; initialize the resolver once per application and map the built provider before navigation.

Source signature evidence: [src/Extensions.Hosting.ReactiveUI.WinForms/HostBuilderReactiveUiExtensions.cs](https://github.com/reactivemarbles/Extensions.Hosting/blob/239f85519e3d1b21ef5f7eb26b3e61c07caf84e4/src/Extensions.Hosting.ReactiveUI.WinForms/HostBuilderReactiveUiExtensions.cs). Runtime platform/database/service behavior has not been executed by this recipe library.

