# CP.Extensions.Hosting.MainUIThread: coordinate a real custom UI initialization and blocking message loop on the calling thread

Reference version 6.1.1 in the existing project. The public methods in [PackageProbe.cs](Probe.CP.Extensions.Hosting.MainUIThread/PackageProbe.cs) perform the operation; this project is a callable recipe library.

## Standalone

Call the package's Build/Configure/Run method with the inputs described in its signature. Configuration methods run before host.Build(). For returned hosts, use a using statement and await RunAsync(cancellationToken) in the application's entry point. Native startup needs the platform workload and an interactive session; compiling this library does not exercise that startup.

```csharp
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.UiThread;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void RunCustomMessageLoop(IServiceProvider services, Action initializeUi, Action messageLoop)
    {
        using var thread = new CustomUiThread(services, initializeUi, messageLoop);
        thread.Start();
    }

    public static void AddAcquisitionWorker(HostApplicationBuilder builder, IHostedService acquisitionWorker)
    {
        ArgumentNullException.ThrowIfNull(acquisitionWorker);
        builder.Services.AddSingleton(new AcquisitionWorkerHandle(acquisitionWorker));
        builder.Services.AddHostedService(sp => sp.GetRequiredService<AcquisitionWorkerHandle>().Worker);
    }
}
public sealed record AcquisitionWorkerHandle(IHostedService Worker);
public sealed class CustomUiThread : BaseUiThread<BaseUiContext>
{
    private readonly Action _initializeUi;
    private readonly Action _messageLoop;
    public CustomUiThread(IServiceProvider services, Action initializeUi, Action messageLoop)
        : base(services, useDedicatedUiThread: false)
    {
        ArgumentNullException.ThrowIfNull(initializeUi);
        ArgumentNullException.ThrowIfNull(messageLoop);
        _initializeUi = initializeUi;
        _messageLoop = messageLoop;
    }
    protected override void PreUiThreadStart() => _initializeUi();
    protected override void UiThreadStart()
    {
        try { _messageLoop(); }
        finally { HandleApplicationExit(); }
    }
}

```

## Combined acquisition service

Create HostApplicationBuilder, perform the configuration above, and call AddAcquisitionWorker(builder, acquisitionWorker) before builder.Build(). Supply your MQTT/PLC BackgroundService as acquisitionWorker. Both registrations resolve the same worker; UI close/service stop cancels its ExecuteAsync token. The worker must release its device subscriptions in StopAsync and remain independent of UI control types. Dispose view subscriptions when their view deactivates. Await host.RunAsync(token), which owns stop and disposal orchestration; do not block the UI dispatcher.

Expected operation: coordinate a real custom UI initialization and blocking message loop on the calling thread. Expected failure/lifetime boundary: register BaseUiContext as a singleton before calling; invoke on the framework-required UI thread; returning from the loop marks IsRunning false and requests linked host shutdown; required abstract base is used only at the adapter boundary.

Source signature evidence: [src/Extensions.Hosting.MainUIThread/BaseUiThread.cs](https://github.com/reactivemarbles/Extensions.Hosting/blob/239f85519e3d1b21ef5f7eb26b3e61c07caf84e4/src/Extensions.Hosting.MainUIThread/BaseUiThread.cs). Runtime platform/database/service behavior has not been executed by this recipe library.

