# Data ecosystem labs

Run commands from this folder so global.json selects stable SDK 10.0.401 and the MTP runner.

```powershell
dotnet build Data.slnx
dotnet test --solution Data.slnx --coverage --coverage-output-format cobertura
dotnet run --project Collections
dotnet run --project IoT
dotnet run --project Mqtt/Lean/Mqtt.Lean.csproj
dotnet run --project Mqtt/Reactive/Mqtt.Reactive.csproj
dotnet run --project Integrated
```

Collections demonstrates DynamicData 9.4.33 and both ReactiveList 5.5.0 variants. IoT demonstrates IoT-Driver.Core 2.0.0 typed simulator readback and scripted transport failure. MQTT projects demonstrate the lean and System.Reactive client/server packages at 5.2.0 with a real local broker, unique topics and QoS 1 delivery. Integrated composes simulator acquisition, quality filtering, keyed current state, observable history, actual MQTT delivery, and a console screen projection. The screen is not a desktop control: dispatch on the platform UI scheduler before binding a desktop collection.

Five TUnit 1.73.5 test executables cover collection identity/order/lifetime, simulator results, both MQTT tracks, and the combined workflow including rejected read/write and precancellation. Mtpunittestmcp reads their Cobertura reports; its available tools inspect coverage and do not launch tests.

Read companion-book chapter 28, Live data and industrial integration, for every driver, support, generator, bridge, RPC, topic-template and hosting package's source-backed standalone recipe and combination exercise. These console labs exercise Core, collections and MQTT client/server. Hardware recipes require the documented PLC, route or serial fixture; they have not been hardware-verified here. Generator and hardware adapter recipes are source-backed exercises unless explicitly identified as built executable projects.

The local broker chooses an ephemeral port. Reserving then releasing it before broker startup leaves a small port-allocation race; startup errors surface to the caller. Hardware and network commissioning must configure explicit endpoints and permissions.
