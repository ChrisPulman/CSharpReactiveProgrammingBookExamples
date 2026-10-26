# Listings 53–78

These companions use the packages taught in the manuscript. The runnable entry points are TUnit executables; production listing code resides in separate libraries so the coverage reports contain the teaching code.

| Listings | Folder | Behavior |
|---|---|---|
| 53–56 | `Industrial` | Indexed collections, actual S7 PLC reads and writes against a managed simulator, command acknowledgement and timeout, resilient MQTT publication to a local broker |
| 57–59 | `UI/Platforms` | Actual WPF startup, Blazor HTML rendering and reactive rerender, CrissCross hosted WPF navigation |
| 60–64 | `UI/Core` | Generated ReactiveUI properties, bounded DynamicData state, Refit responses, SQLite Akavache cache, subscription ownership across a lean signal boundary |
| 65 | `UI/Validation` | Reactive validation changes from invalid to valid and back |
| 66–78 | `Streams` | PLC-to-MQTT composition, indexed views, exact virtual-time freshness, concrete binary parsing, sharing, cancellation, pooling, and disposable DynamicData rows |

Run commands inside `samples/BookListings` to use its pinned stable .NET 10 SDK and Microsoft.Testing.Platform runner. Each test executable supports `dotnet run --project <project> -- --coverage --coverage-output-format cobertura`. The root companion solution provides an aggregate build and test gate.

The managed S7 simulators bind to `127.0.0.2:102` and `127.0.0.3:102`; MQTT test brokers choose local ephemeral ports. Physical PLC hardware is not required. Simulator sources include their upstream MIT attribution and license.

CrissCross WPF 5.0.1 and ReactiveUI.Validation 8.1.0 use the current ReactiveUI 26.0.1 package family. WPF, Blazor, validation, and core examples have their own projects.

The root companion index maps every excerpt to its compiled source and behavior test.

