using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.AppServices;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureStation(HostApplicationBuilder builder, string stationId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(stationId);
        builder.ConfigureSingleInstance(mutex => mutex.MutexId = $"Book.Acquisition.{stationId}");
    }

    public static void AddAcquisitionWorker(HostApplicationBuilder builder, IHostedService acquisitionWorker)
    {
        ArgumentNullException.ThrowIfNull(acquisitionWorker);
        builder.Services.AddSingleton(new AcquisitionWorkerHandle(acquisitionWorker));
        builder.Services.AddHostedService(sp => sp.GetRequiredService<AcquisitionWorkerHandle>().Worker);
    }
}
public sealed record AcquisitionWorkerHandle(IHostedService Worker);


