# Companion samples for listings 27–52

These projects preserve the packages and APIs taught by the book. Each replacement
is mapped to its source file and project in the root companion index.

`State` demonstrates deterministic virtual time and DynamicData cache batches.
Run its TUnit examples from this folder:

```powershell
dotnet run --project State/State.csproj -c Release
```

The project supplies the actual Microsoft.Reactive.Testing and DynamicData packages.
Its tests check emitted values, exact virtual times, heartbeat expiry cancellation,
and cache change reasons. The first two throttle inputs occur before Rx's usual
default test subscription time, so the example explicitly subscribes at tick 1.

Run the other finite demonstrations and TUnit scenarios from this folder:

```powershell
dotnet run --project Primitives/Demo/Primitives.Demo.csproj -c Release
dotnet run --project Primitives/Tests/Primitives.Tests.csproj -c Release
dotnet run --project ReactiveUI/Tests/ReactiveUI.Listings.Tests.csproj -c Release
dotnet run --project ReactiveUI/Blazor/Tests/ReactiveUI.Blazor.Listings.Tests.csproj -c Release
dotnet run --project ReactiveUI/Wpf/Tests/ReactiveUI.Wpf.Listings.Tests.csproj -c Release
dotnet run --project Industrial/Industrial.csproj -c Release
dotnet run --project Industrial/S7/BookListing39.csproj -c Release
```

The WPF startup example requires Windows. MQTT and Modbus examples start local protocol peers; the S7 example starts a managed S7 protocol simulator on 127.0.0.1:102. The industrial projects use the consolidated IoT-Driver family version 2.0.0. The serial example exercises both TCP loopback and the production serial wrapper through an in-memory port pair. PLC_IP and SERIAL_PORT opt into physical hardware; physical commissioning has not been verified here.

Source context and execution evidence are recorded beside each listing in the
mapping files. All test assertions use TUnit.


