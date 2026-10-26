# CP.Extensions.Hosting.Identity.EntityFrameworkCore.SqlServer: configure SqlServer Identity stores and query an operator through a scoped UserManager

Reference version 6.1.1 in the existing project. The public methods in [PackageProbe.cs](Probe.CP.Extensions.Hosting.Identity.EntityFrameworkCore.SqlServer/PackageProbe.cs) perform the operation; this project is a callable recipe library.

## Standalone

Call the package's Build/Configure/Run method with the inputs described in its signature. Configuration methods run before host.Build(). For returned hosts, use a using statement and await RunAsync(cancellationToken) in the application's entry point. Native startup needs the platform workload and an interactive session; compiling this library does not exercise that startup.

```csharp
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ReactiveMarbles.Extensions.Hosting.Identity.EntityFrameworkCore;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureOperatorStore(HostApplicationBuilder builder, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        builder.Configuration["ConnectionStrings:Operators"] = connectionString;
        builder.AddSqlServerWithIdentity<OperatorDb>("Operators",
            static (_, options) => new OperatorDb(options),
            static services => services.AddIdentityCore<IdentityUser>().AddRoles<IdentityRole>(),
            ServiceLifetime.Scoped);
    }
    public static async Task<string?> FindOperatorAsync(IHost host, string userName)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var user = await users.FindByNameAsync(userName).ConfigureAwait(false);
        return user?.Id;
    }

    public static void AddAcquisitionWorker(HostApplicationBuilder builder, IHostedService acquisitionWorker)
    {
        ArgumentNullException.ThrowIfNull(acquisitionWorker);
        builder.Services.AddSingleton(new AcquisitionWorkerHandle(acquisitionWorker));
        builder.Services.AddHostedService(sp => sp.GetRequiredService<AcquisitionWorkerHandle>().Worker);
    }
}
public sealed record AcquisitionWorkerHandle(IHostedService Worker);
public sealed class OperatorDb(DbContextOptions<OperatorDb> options) : IdentityDbContext<IdentityUser>(options) { }

```

## Combined acquisition service

Create HostApplicationBuilder, perform the configuration above, and call AddAcquisitionWorker(builder, acquisitionWorker) before builder.Build(). Supply your MQTT/PLC BackgroundService as acquisitionWorker. Both registrations resolve the same worker; UI close/service stop cancels its ExecuteAsync token. The worker must release its device subscriptions in StopAsync and remain independent of UI control types. Dispose view subscriptions when their view deactivates. Await host.RunAsync(token), which owns stop and disposal orchestration; do not block the UI dispatcher.

Expected operation: configure SqlServer Identity stores and query an operator through a scoped UserManager. Expected failure/lifetime boundary: apply your Identity migrations before querying; registration alone does not create a database; connection failures propagate; dispose each query scope; never store UserManager in a singleton.

Source signature evidence: [src/Extensions.Hosting.Identity.EntityFrameworkCore/HostBuilderEntityFrameworkCoreExtensions.cs](https://github.com/reactivemarbles/Extensions.Hosting/blob/239f85519e3d1b21ef5f7eb26b3e61c07caf84e4/src/Extensions.Hosting.Identity.EntityFrameworkCore/HostBuilderEntityFrameworkCoreExtensions.cs). Runtime platform/database/service behavior has not been executed by this recipe library.


