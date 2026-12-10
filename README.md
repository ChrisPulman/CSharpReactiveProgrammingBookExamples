# CSharp Reactive Programming Book Examples

Standalone and combined reactive .NET examples for the CSharp Reactive Programming book. The repository contains runnable source, tests, platform fragments and the setup notes needed to use them.

Clone this repository, then run commands from its root:

```powershell
git clone https://github.com/ChrisPulman/CSharpReactiveProgrammingBookExamples.git
cd CSharpReactiveProgrammingBookExamples
dotnet restore Examples.slnx --locked-mode --disable-parallel
dotnet build Examples.slnx --configuration Release --no-restore -warnaserror -m:1 --disable-build-servers
dotnet test --solution Examples.slnx --configuration Release --max-parallel-test-modules 1
```

The root `global.json` selects Microsoft.Testing.Platform; use an installed SDK that supports the projects' target frameworks. Package versions are managed in the root `Directory.Packages.props`, and package lock files preserve the release graph. Windows is required for the aggregate solution's WPF and Windows Forms projects. The portable family solutions can be used separately where their project target frameworks permit it. Native MAUI, Uno, WinUI and Android fragments identify the additional host/workload they require.

| Family | Entry point | What to try |
|---|---|---|
| Numbered book listings | [BookListings](samples/BookListings/README.md) | Operators, commands, bindings, collections, protocol seams and resource ownership |
| Complete application | [FactoryScope](samples/FactoryScope/README.md) | Simulated telemetry, alarm state, WPF dashboard, Blazor state and edge service |
| Windows primitives and animation | [Windows](samples/Ecosystem/Windows/README.md) | Capture, monitoring, visual transitions and a ReactiveUI combination |
| Hosting and composition | [Hosting](samples/Ecosystem/Hosting/README.md) | Application lifetime, navigation, scoped persistence, plugins and package-specific platform recipes |
| ReactiveUI and generators | [UI](samples/Ecosystem/UI/README.md) | Generated state, validation, native binding and platform setup |
| Data and transports | [Data](samples/Ecosystem/Data/README.md) | Simulator readings, quality filtering, live collections and real loopback MQTT |
| HTTP, caching and resolution | [Services](samples/Ecosystem/Services/README.md) | Deterministic HTTP, cache policy, SQLite persistence, service resolution and logging |
| Primitives | [Primitives](samples/Ecosystem/Primitives/README.md) | Core-only contracts, current state, async observation, generated events and compatibility boundaries |

Start with a single family solution before using `Examples.slnx`. Each family README supplies its expected output and execution limits. TUnit tests use awaited TUnit assertions. Hardware commissioning and native GUI execution are separate from simulator/loopback tests or library compilation.

The package manifest records the upstream release and the local example for each package-producing project. Source-only previews and test infrastructure are identified separately from published application packages.

