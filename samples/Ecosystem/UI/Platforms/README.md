## Platform integrations: choose the host and observable family

ReactiveUI 26.0.1 publishes a lean platform package and a `.Reactive` package for each host. They are distinct compiled APIs. In the lean examples, `ReactiveObject`, `ReactiveCommand`, activation and the builder live in `ReactiveUI` and `ReactiveUI.Builder`; `ReactiveCommand.Create(Action)` returns `ReactiveCommand<ReactiveUI.Primitives.RxVoid, ReactiveUI.Primitives.RxVoid>`. In the System.Reactive examples these become `ReactiveUI.Reactive`, `ReactiveUI.Reactive.Builder` and `ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit>`. Keep a single family through a view, its model, commands and scheduler. A package suffix does not merely add operator extensions to the same types.

The paired projects in `samples/Ecosystem/UI/Platforms` intentionally contain concrete imports and concrete command types. Read `Wpf/CounterViewModel.cs` and `Wpf.Reactive/CounterViewModel.cs` side by side. Both expose a count with change notification and an increment command, but the unit and command namespaces differ. The command owns resources and implements disposal; the host that creates the model must dispose it when that model's lifetime ends. View deactivation disposes binding subscriptions, not the model itself.

Every project pins its platform package. The 26.0.1 platform pins and Avalonia 12.1.6 pins were checked against NuGet on 8 October 2026. `Platforms/package-pins.json` records the package identities. Avalonia has older, numerically larger historical versions; select the most recently published **listed stable release**, rather than treating the largest number in the flat-container index as the newest release. The matching core and DI `.Reactive` releases are 12.1.6. [NuGet's 12.1.6 package](https://www.nuget.org/packages/ReactiveUI.Avalonia/12.1.6) contains repository commit `26f23b50cfce6f5095b87bbe7f2391de6d360934`, matching the downloaded source.

### WPF: bindings belong to the visible view

Install `ReactiveUI.Wpf` 26.0.1 for the lean model, or `ReactiveUI.Wpf.Reactive` 26.0.1 for System.Reactive. The paired `Wpf*/Example.csproj` files target `net10.0-windows` with `UseWPF=true`. `CounterView.Configure()` calls the family-specific `RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp()`; call it on the UI thread during application startup, before constructing reactive views. The WPF module configures platform activation, converters, binding services and dispatching.

`CounterView` composes a `TextBlock` and `Button` inside a stack panel. `WhenActivated` adds a one-way count binding and command binding to the activation disposables. `Count` is converted explicitly to text. When the view leaves the visual tree, both registrations are disposed; reactivation creates a fresh pair. This prevents a hidden view from retaining model subscriptions and avoids duplicate event handlers after reopening it. The platform's `ReactiveUserControl<T>` is the view adapter; the counter model contains no WPF control or dispatcher.

Use the compiled library from a WPF application's startup:

```csharp
CounterView.Configure();
var view = new CounterView();
new System.Windows.Window { Content = view }.Show();
```

The host decides the model lifetime. If it supplies a persistent model instead of the example's local model, preserve it across view activation and dispose it when the owning document or screen closes.

### Windows Forms: activation follows native control lifetime

Install `ReactiveUI.Winforms` or `ReactiveUI.Winforms.Reactive`, both 26.0.1. `Winforms*/Example.csproj` sets `UseWindowsForms=true`. The base control is in `ReactiveUI.Winforms` or `ReactiveUI.Reactive.Winforms`, whereas WPF's base control is directly in `ReactiveUI` or `ReactiveUI.Reactive`. The setup spelling is `WithWinForms()` even though the package ID uses `Winforms`.

Run `CounterView.Configure()` before constructing the form. Host the counter inside a form's `Controls` collection. `CountLabel.Text` and `IncrementButton` use the same activation-scoped binding pattern as WPF, but they are real Windows Forms controls. The adapter handles native activation detection; a `Label` is not a WPF `TextBlock`, and no XAML namespace is involved. Keep `Application.Run(form)` and startup on the STA UI thread in the executable host. These library projects compile the bindings without opening a desktop window.

### Blazor: each component owns its renderer dispatch

Install `ReactiveUI.Blazor` or `ReactiveUI.Blazor.Reactive`, both 26.0.1. The Razor library projects include the ASP.NET Core framework reference. `Counter.razor` derives from the matching `ReactiveComponentBase<CounterViewModel>`, constructs the model during `OnInitialized`, renders its count and invokes its command through `ICommand` from `@onclick`. This is genuine command execution: the command's `Execute` observable is cold, whereas the `ICommand` adapter used by a button performs execution.

`Startup.ConfigureServer()` calls `WithBlazor()`. `Startup.ConfigureWebAssembly()` chooses `WithBlazorWasmScheduler()`. Source `BlazorReactiveUIBuilderExtensions.cs` explicitly documents the server scheduler as current-thread scheduling: Blazor Server has a dispatcher per circuit, so a process-wide scheduler cannot stand in for a component renderer. The reactive base component marshals render notifications through its component dispatcher. Add the Razor library to a real Blazor host and use `<Counter />` from the `Book.Platforms` namespace; browser hosting, interactive render modes and service scope belong to that host.

Do not replace the base component with an arbitrary timer that calls `StateHasChanged` from a background thread. If an external producer needs to alter component state, use `InvokeAsync` at the component boundary. Dispose a locally owned counter model when its host lifetime ends; the base component's subscription cleanup does not establish ownership of every model assigned to it.

### Drawing: register a bitmap loader, then use it

Install `ReactiveUI.Drawing` or `ReactiveUI.Drawing.Reactive` 26.0.1. The sample targets Windows because `Drawing/Registrations.cs` only registers `Splat.IBitmapLoader` for Windows or .NET Framework. The portable registration branch validates its argument but registers no loader. A portable compile therefore cannot prove that image loading exists at runtime.

`DrawingSetup.Configure()` initializes core services, casts the result back to the matching `IReactiveUIBuilder`, and calls `WithDrawing().BuildApp()`. The cast matters: `WithCoreServices()` is inherited from the Splat builder and returns `IAppBuilder`, so directly appending `WithDrawing()` does not compile. In a WPF application use `WithWpf().WithDrawing().BuildApp()` instead; the WPF setup preserves the ReactiveUI builder contract.

`DrawingPreview.LoadAsync(IBitmapLoader, filePath)` opens the image stream, awaits the actual `loader.Load(stream, 128, 128)` result and throws a precise error if no bitmap is produced. The stream stays alive until asynchronous loading completes. The caller owns the returned bitmap and disposes it when no longer displayed. Resolve or inject the registered `IBitmapLoader` after startup; then use the bitmap's native conversion for the chosen host. This package provides bitmap operations rather than a new reactive image control.

### Blend: make a stream drive a native action

Install `ReactiveUI.Blend` or `ReactiveUI.Blend.Reactive` 26.0.1 into a WPF project. `BlendSetup.Attach(element, events, output)` creates the matching `ObservableTrigger`, binds its `Observable` property to an actual `IObservable<object>` and adds a concrete `ShowCountAction`. The action updates the supplied WPF `TextBlock` whenever the stream emits. The trigger is attached through `Microsoft.Xaml.Behaviors.Interaction.GetTriggers(element)`, which gives it the element's attachment lifetime.

For example, expose a command result stream mapped to objects and pass it with the output control. In a `.Reactive` project, use `System.Reactive.Linq.Select`; in a lean project use the corresponding Primitives signal operations. Avoid mixing a System.Reactive `Unit` command with a lean model and pretending the type identities are interchangeable.

`FollowObservableStateBehavior` is the second integration: give it an `IObservable<string>` containing names of states defined on the target element's `VisualStateGroup`, and set its `TargetObject`. Each emission selects a state. The stream supplies state names, while WPF storyboards define the visual transitions. Source `ObservableTrigger.cs` and `FollowObservableStateBehavior.cs` show that errors end a subscription unless the configured resubscription option is enabled. Only enable automatic resubscription for a stream whose retry semantics are meaningful.

### Avalonia: ten packages, five startup choices, two families

Install exactly one startup choice from the following table, all pinned to 12.1.6. A DI integration brings its matching Avalonia core dependency transitively. Every row has its own lean and `.Reactive` project and real registration callback; these are not labels on an unused reference.

| Lean package and `.Reactive` counterpart | Concrete sample directories | Startup registration |
| --- | --- | --- |
| `ReactiveUI.Avalonia`, `ReactiveUI.Avalonia.Reactive` | `Avalonia`, `Avalonia.Reactive` | `UseReactiveUI(_ => { })` |
| `ReactiveUI.Avalonia.Autofac`, `ReactiveUI.Avalonia.Autofac.Reactive` | `Avalonia.Autofac`, `Avalonia.Autofac.Reactive` | `UseReactiveUIWithAutofac(container => container.RegisterType<CounterViewModel>())` |
| `ReactiveUI.Avalonia.DryIoc`, `ReactiveUI.Avalonia.DryIoc.Reactive` | `Avalonia.DryIoc`, `Avalonia.DryIoc.Reactive` | `UseReactiveUIWithDryIoc(container => container.Register<CounterViewModel>())` |
| `ReactiveUI.Avalonia.Microsoft.Extensions.DependencyInjection`, matching `.Reactive` | `Avalonia.Microsoft.Extensions.DependencyInjection` and matching `.Reactive` | `UseReactiveUIWithMicrosoftDependencyResolver(services => services.AddTransient<CounterViewModel>())` |
| `ReactiveUI.Avalonia.Ninject`, `ReactiveUI.Avalonia.Ninject.Reactive` | `Avalonia.Ninject`, `Avalonia.Ninject.Reactive` | `UseReactiveUIWithNinject(kernel => kernel.Bind<CounterViewModel>().ToSelf())` |

Read `Startup.Configure()` and `CounterView` in the row matching your container. These are compileable library recipes; add the Avalonia desktop host, theme, application lifetime and platform detection in the executable application. `CounterView` uses actual Avalonia `TextBlock` and `Button` controls with activation-scoped one-way and command bindings. The small view constructs a local model to keep its binding lesson independent of container resolution. In an application, register the view and supply a model resolved from the same container configured by the selected startup callback. `IViewFor<CounterViewModel>` registration is necessary for view location; a model registration alone does not register a view.

The lean extensions and controls are in `ReactiveUI.Avalonia`; their System.Reactive counterparts are in `ReactiveUI.Avalonia.Reactive`. The DI extensions are respectively in `ReactiveUI.Avalonia.Splat` and `ReactiveUI.Avalonia.Reactive.Splat`. Import `Autofac`, `DryIoc` or `Microsoft.Extensions.DependencyInjection` to bring the corresponding registration extensions into scope. Do not copy the stale `Avalonia.ReactiveUI.Splat` namespace shown in one README section: the compiled source and all ten projects verify the actual names.

The release's `UseReactiveUI` overload requires `Action<ReactiveUIBuilder>`; the package README's parameterless example does not compile against 12.1.6. Use an explicit empty callback when no custom registrations are needed. The Microsoft DI extension builds its provider during setup, so register all services and views in that callback. Adding a service to a separate collection afterward does not alter the built provider.

### MAUI, AndroidX and WinUI: host-specific fragments

The six package directories contain separate namespace-correct models and host fragments for `ReactiveUI.Maui[.Reactive]`, `ReactiveUI.AndroidX[.Reactive]` and `ReactiveUI.WinUI[.Reactive]`, all 26.0.1. Their `.cs.txt` suffix deliberately keeps them out of the portable solution. They were source-reviewed, not compiled or exercised in a native host during this revision.

MAUI's `CounterPage.cs.txt` uses `ReactiveContentPage<CounterViewModel>`, composes a native `Label` and `Button`, and registers activation bindings. Its configuration method accepts the actual `IDispatcher` and calls `WithMaui(dispatcher)`. Call it during native application startup. Keep the MAUI template's platform entry points, assets and `UseMaui` settings, and install compatible workloads outside this revision's verification workflow if the host requires them.

AndroidX's `CounterActivity.cs.txt` uses `ReactiveAppCompatActivity<CounterViewModel>`, creates native widgets during `OnCreate`, installs a vertical layout with `SetContentView`, and uses `WithAndroidX()` plus the two activation bindings. In production, initialize the application-wide builder in the Android `Application` rather than rebuilding it for every recreated activity. Add the activity manifest/attribute and compatible AndroidX theme in the executable host. Activity recreation and fragment back-stack behavior require emulator/device validation.

WinUI's `CounterView.cs.txt` uses the release's `ReactiveUserControl<CounterViewModel>`, native `Microsoft.UI.Xaml.Controls` controls and `WithWinUI()` setup. Call configuration from `App.OnLaunched` on the dispatcher thread, then put the view inside a WinUI window. Preserve the Windows App SDK template's bootstrap and packaging settings. Native startup, dispatcher affinity and teardown have not been validated by merely compiling the Windows-neutral projects.

### Verification and source evidence

The twenty `Example.csproj` projects cover both families for WPF, Windows Forms, Blazor, Drawing, Blend and all ten Avalonia packages. Run `dotnet build samples/Ecosystem/UI/Platforms/<directory>/Example.csproj` from the repository. The source-revision validation built these projects successfully; compilation verifies overloads, command unit types, control namespaces, DI registration APIs and Razor compilation. These projects are libraries; compilation does not prove a native application launch, correct visuals or a browser interaction.

[ReactiveUI 26.0.1 source](https://github.com/reactiveui/ReactiveUI/tree/26.0.1/src): `ReactiveShim.props` defines the family seam; `ReactiveUI.Shared/Builder/RxAppBuilder.cs` defines builder creation; `ReactiveUI.Wpf.Shared/Builder/WpfReactiveUIBuilderExtensions.cs`, `ReactiveUI.Winforms/Builder/WinFormsReactiveUIBuilderExtensions.cs`, and each other platform's `Builder` directory define exact setup. `ReactiveUI.Blazor/ReactiveComponentBase.cs` and `Internal/ReactiveComponentHelpers.cs` define component rendering/lifetime. Drawing and Blend source files cited above establish their runtime roles.

[ReactiveUI.Avalonia v12.1.6 source](https://github.com/reactiveui/ReactiveUI.Avalonia/tree/v12.1.6/src): `ReactiveUI.Avalonia/AppBuilderExtensions.cs`, `ReactiveUserControl.cs`, and each DI package's `AvaloniaMixins.cs` establish the reviewed APIs. The package's own showcase is a useful larger application after these small lessons: its views combine navigation, interactions and activation, while these projects isolate a single platform boundary for comparison.
