# ReactiveUI listings 44–49 and 51

The companion sources use three separate assemblies because ReactiveUI 26.0.1 has distinct primitives and System.Reactive APIs:

- `ReactiveUI.Listings.csproj`: System.Reactive commands, generated properties/commands, generated binding, and DynamicData projections. References ReactiveUI.Reactive 26.0.1, ReactiveUI.Binding.Reactive 9.1.0, ReactiveUI.SourceGenerators 4.2.0, and DynamicData 9.4.33.
- `Wpf/ReactiveUI.Wpf.Listings.csproj`: ReactiveUI.Wpf 26.0.1 startup. Its builder runs on a WPF dispatcher thread. The sample has no visible window; `App.OnStartup` demonstrates application initialization.
- `Blazor/ReactiveUI.Blazor.Listings.csproj`: ReactiveUI.Blazor 26.0.1 and ReactiveUI.Primitives.Async 9.0.0. `await BlazorStartup.Build(args).RunAsync()` starts the server. `/search` renders the component. The model exposes `ISignalAsync.Values`; its awaited subscriber crosses `InvokeAsync` before changing bound state. The component owns an `IAsyncDisposable` subscription and awaits its disposal after cancellation.

Each assembly has a TUnit executable test project in its `Tests` directory. Coverage reports are in `TestResults`; inspect them with Mtpunittestmcp. Core authored classes have complete line coverage, while generated interceptor metadata lowers overall measured coverage. WPF covers the startup builder on an STA dispatcher, not a visible application launch.
