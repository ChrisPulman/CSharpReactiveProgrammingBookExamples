using FactoryScope.Application.Services;
using FactoryScope.Domain.Interfaces;
using FactoryScope.Infrastructure.Messaging;
using FactoryScope.Infrastructure.Services;
using FactoryScope.Infrastructure.Simulation;
using FactoryScope.Edge.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var demoSeconds = args is ["--demo-seconds", var durationText] && int.TryParse(durationText, out var seconds) && seconds > 0 ? seconds : 0;
var builder = Host.CreateApplicationBuilder(demoSeconds > 0 ? Array.Empty<string>() : args);

builder.Services.AddSingleton<ISystemClock, SystemClock>();
builder.Services.AddSingleton<IDeviceTelemetrySource, SimulatedTelemetrySource>();
builder.Services.AddSingleton<ICommandPublisher, ConsoleCommandPublisher>();
builder.Services.AddHostedService<EdgeGatewayService>();

using var shutdown = new CancellationTokenSource();
if (demoSeconds > 0) shutdown.CancelAfter(TimeSpan.FromSeconds(demoSeconds));
await builder.Build().RunAsync(shutdown.Token);

