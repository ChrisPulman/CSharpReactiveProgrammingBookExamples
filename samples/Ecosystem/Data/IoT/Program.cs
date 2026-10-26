using Book.Data.IoT;
using IoT.Driver.Core;

var pump = new PumpSimulator();
var write = await pump.Client.WriteAsync(pump.Speed, 1450, CancellationToken.None);
if (!write.Succeeded) throw new InvalidOperationException(write.Error);
var read = await pump.Client.ReadAsync(pump.Speed, CancellationToken.None);
if (!read.Succeeded) throw new InvalidOperationException(read.Error);
Console.WriteLine($"{pump.Speed.Name} = {read.Value} rpm");
pump.Client.Script.Enqueue(SimulatorOperationKind.Read, SimulatorOutcome.Failure("link offline"));
var fault = await pump.Client.ReadAsync(pump.Speed, CancellationToken.None);
Console.WriteLine($"Fault reported: {fault.Error}");
