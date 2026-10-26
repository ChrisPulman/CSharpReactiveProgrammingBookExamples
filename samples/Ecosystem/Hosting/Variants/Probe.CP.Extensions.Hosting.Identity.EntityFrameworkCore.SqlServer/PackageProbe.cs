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


