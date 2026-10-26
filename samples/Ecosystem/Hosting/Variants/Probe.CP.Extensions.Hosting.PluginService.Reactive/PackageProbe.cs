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


