using Hosting.Core;
using Microsoft.Extensions.DependencyInjection;

using var host = Composition.Build();
await host.StartAsync();
var device = host.Services.GetRequiredService<DeviceSession>();
var reading = device.Read(85);
Console.WriteLine($"{reading.DisplayText}: {reading.StatusText}");
Console.WriteLine(device.Read(null, false).StatusText);
await host.StopAsync();
Console.WriteLine($"Connected={device.Connected}; disconnects={device.DisconnectCount}");
