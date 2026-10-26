using Book.Data.Integrated;

var result = await TelemetryWorkflow.RunAsync(CancellationToken.None);
Console.WriteLine($"UI: {result.Screen}; MQTT: {result.Delivery.Payload}; accepted history: {result.HistoryCount}");
