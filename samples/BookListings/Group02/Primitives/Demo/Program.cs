using var temperatures = new TemperatureBus(value => Console.WriteLine($"Fahrenheit={value}"));
temperatures.Publish(-300);
temperatures.Publish(100);
using var status = new DeviceStatus();
status.MarkRunning();
foreach (var reading in await AsyncObservers.PersistAsync("readings.csv", CancellationToken.None))
    Console.WriteLine($"Persisted {reading.DeviceId}={reading.Value}");
foreach (var operation in await AsyncObservers.WriteAndAuditAsync(CancellationToken.None))
    Console.WriteLine(operation);
