using CrissCross;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ReactiveMarbles.Extensions.Hosting.Plugins;
using ReactiveMarbles.Extensions.Hosting.UiThread;

namespace Hosting.Core;

/// <summary>Owns a fake device connection independently of any view.</summary>
public sealed class DeviceSession : IHostedService
{
    public bool Connected { get; private set; }
    public int DisconnectCount { get; private set; }
    public Task StartAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Connected = true;
        return Task.CompletedTask;
    }
    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (Connected) { Connected = false; DisconnectCount++; }
        return Task.CompletedTask;
    }
    public ProcessValueState Read(double? value, bool quality = true) =>
        new("Tank", value, "°C", 0, 100,
            new ProcessValueOptions { HighAlarmLimit = 80, IsGoodQuality = quality });
}

/// <summary>Registers an existing service without inheriting a plug-in base class.</summary>
public sealed class DevicePlugin : IPlugin
{
    public void ConfigureHost(object hostBuilderContext, IServiceCollection services)
    {
        services.AddSingleton<DeviceSession>();
        services.AddHostedService(static sp => sp.GetRequiredService<DeviceSession>());
        services.AddSingleton<IUiContext>(new BaseUiContext { IsLifetimeLinked = true });
    }
}

/// <summary>Creates a bounded host whose device lifetime follows explicit start and stop.</summary>
public static class Composition
{
    public static IHost Build()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        new DevicePlugin().ConfigureHost(builder, builder.Services);
        return builder.Build();
    }
}
