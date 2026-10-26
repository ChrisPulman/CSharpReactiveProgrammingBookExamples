# MQTT loopback lessons

Run from the parent Data folder:

```powershell
dotnet run --project Mqtt/Lean/Mqtt.Lean.csproj
dotnet run --project Mqtt/Reactive/Mqtt.Reactive.csproj
dotnet run --project Mqtt/Tests/Mqtt.Tests.csproj -- --coverage --coverage-output-format cobertura
dotnet run --project Mqtt/ReactiveTests/Mqtt.Reactive.Tests.csproj -- --coverage --coverage-output-format cobertura
```

Both tracks pin MQTTnet.Rx client/server 5.2.0. The shared loopback starts its own broker, waits for SUBACK, and sends QoS 1 data. TUnit 1.73.5 tests assert delivered payload, topic, QoS, broker connection, and cancellation. For the full package definitions and integration recipes, inspect the [MQTTnet.Rx release source](https://github.com/ChrisPulman/MQTTnet.Rx/tree/0f3886811d421decf22858c894ffbbf438517167) and companion-book chapter 28. Bridge lessons require device fixtures; these two demos exercise client/server transport.
