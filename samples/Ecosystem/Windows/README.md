# Windows ecosystem lessons

Companion book: chapter 25, Windows reactive primitives. Package definitions: [CP.ReactiveUI.Primitives.Windows v1.0.0](https://github.com/ChrisPulman/CP.ReactiveUI.Primitives.Windows/tree/0754f7975d1b5b49f1d810caec946d1d0d622a36/src) and [AnimationRx v3.2.0](https://github.com/ChrisPulman/AnimationRx/tree/123d2752a07a0567a64a7041df96f07c00e19545/src).

From this directory build with dotnet build Windows.slnx -c Release. Run TUnit with dotnet run --project Windows.Tests/Windows.Tests.csproj -c Release -- --coverage --coverage-output-format cobertura --results-directory TestResults. Run the interactive WPF combination with dotnet run --project CombinedWpf/CombinedWpf.csproj -c Release.

SDK 10.0.401 is pinned. WpfLean and WpfReactive cover desktop snapshot reads and effects. AvaloniaLean and AvaloniaReactive cover deterministic trajectories and compiled translation adapters. CoreAndIntegrations covers cold operations, cancellation forwarding, browser-version parsing, deferred navigation and injected Citrix session reads. UI/native/provider adapters are compile verified; deterministic behaviors have awaited TUnit assertions.
