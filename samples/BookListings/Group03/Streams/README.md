# Stream and resource examples (listings 66–78)

`Streams.csproj` is a runnable .NET 10 TUnit executable that references the production library `Production/Streams.Core.csproj`. Each numbered source file contains the teaching code; `Models.cs` supplies the concrete records, parser, decoder, and disposable row. `ListingsTests.cs` and `FreshnessTests.cs` execute normal, invalid-input, scheduling, sharing, disposal, and failure behavior.

From this directory:

```powershell
dotnet run --project Streams.csproj -c Release -- --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
```

The PLC test uses the actual `IoT-Driver.S7PlcRx.Reactive` driver over ISO-on-TCP against the managed S7 simulator on **127.0.0.3:102**. The simulator and test MQTT broker bind only local addresses. The MQTT broker uses an ephemeral port. No physical PLC is required. Production code registers `Line1Temperature` at `DB1.DBD0`; the host owns the PLC and MQTT client lifetimes.

Schedulers are explicit constructor parameters so tests can use virtual time or an immediate scheduler. A desktop host should pass its UI scheduler for listings 74 and 78. This project does not start a desktop UI.

`ReactiveList.Reactive` is the actual NuGet package that supplies the `CP.Reactive.Collections` namespace. Modern ReactiveUI Rx APIs use `ReactiveUI.Reactive`. The source generator implements `PumpState.PressureBar` and its change notifications.

`Simulator/` contains unmodified MIT sources from ChrisPulman/IoT-DriverCore, repository snapshot `de1468164292`, with its license. They supply the protocol boundary for integration tests. These simulator support files are not book teaching code and their broad protocol surface is not exhaustively tested here.

The root companion index maps every listing to its compiled source and behavior checks. Coverage reports can be generated with the command above.

Verified result: **16 tests passed, none skipped; zero build warnings/errors; 100% line coverage for Streams.Core**. The coverage report measures the production library. It does not measure the broad simulator protocol implementation or the test harness.


