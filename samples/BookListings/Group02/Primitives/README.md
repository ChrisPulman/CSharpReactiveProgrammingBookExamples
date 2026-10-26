# ReactiveUI.Primitives teaching scenarios
Uses published NuGet packages ReactiveUI.Primitives, Async, Blazor and Primitives.Reactive 9.0.0. Primitives.Reactive includes the helper operators previously shipped in Extensions.Reactive.
Run the finite console demonstration:
dotnet run --project Demo/Primitives.Demo.csproj

Run the TUnit behavioral scenarios and collect coverage:
dotnet run --project Tests/Primitives.Tests.csproj -- --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml

The tests exercise persistence, write/audit ordering, quality filtering, temperature conversion, state, sequencer injection with virtual time, disposal, fresh snapshots, and Blazor server rendering.
