using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Logging;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureStationLog(HostApplicationBuilder builder, string configurationFile)
    {
        if (!File.Exists(configurationFile)) throw new FileNotFoundException("Supply the deployed log4net XML configuration.", configurationFile);
        builder.Logging.AddLog4Net(configurationFile, watch: true);
    }

    public static void AddAcquisitionWorker(HostApplicationBuilder builder, IHostedService acquisitionWorker)
    {
        ArgumentNullException.ThrowIfNull(acquisitionWorker);
        builder.Services.AddSingleton(new AcquisitionWorkerHandle(acquisitionWorker));
        builder.Services.AddHostedService(sp => sp.GetRequiredService<AcquisitionWorkerHandle>().Worker);
    }
}
public sealed record AcquisitionWorkerHandle(IHostedService Worker);


