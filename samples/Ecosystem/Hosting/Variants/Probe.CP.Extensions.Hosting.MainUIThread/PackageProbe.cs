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

