using Book.Mqtt;

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
var result = await Loopback.RunAsync("21.5", timeout.Token);
Console.WriteLine($"{result.Topic}: {result.Payload}; QoS={result.Qos}; broker connections={result.Connections}");
