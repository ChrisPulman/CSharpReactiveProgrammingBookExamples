using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ReactiveMarbles.Extensions.Hosting.WinForms;
namespace Hosting.PackageRecipes;

public static class PackageRecipe
{
    public static void ConfigureDashboard(HostApplicationBuilder builder)
    {
        builder.ConfigureWinForms(typeof(DashboardForm), context => context.IsLifetimeLinked = true);
        builder.UseWinFormsLifetime();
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

