# Industrial book listings 53–56

Run from this directory with the .NET 10 SDK:

```powershell
dotnet build Industrial.slnx
dotnet test --solution Industrial.slnx --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
```

`Listings.cs` contains the complete sample helpers. `ListingsTests.cs` executes
retention, alarm transitions, command completion/timeout and resilient MQTT
publication using awaited TUnit assertions. The MQTT test starts a real local
broker on a temporary port and inspects its received packet.

The S7 integration tests start the managed ISO-on-TCP simulator on
`127.0.0.2:102`, register DB1 memory and execute the actual
`IoT-Driver.S7PlcRx.Reactive` NuGet driver. The acknowledgement test mirrors the
request bit into the acknowledgement bit as a minimal simulated PLC program.
The other tests exercise deterministic command timing and the real
`IoT-Driver.Core` logical-tag simulator. Physical commissioning remains a separate
step using the supplied `IRxS7` adapter with the plant's registered tags.

The simulator files under `Simulator/` are copied without modifications from
`ChrisPulman/IoT-DriverCore`, publication snapshot `de1468164292`, and retain
their MIT attribution. The license is included in that directory.
