# CrissCross.Avalonia.Reactive: resolve and render a routed pair

Version: 5.0.1. Track: System.Reactive compatibility.

## Standalone

Initialize the Avalonia application with its ReactiveUI integration and include the CrissCross Avalonia themes before constructing the host. Run `ConfigureAndNavigate` on the UI thread with a `CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost` and a resolved `CrissCross.Reactive.NavigationResolution`. The method sets the non-empty `book-main` host name before `navigationOwner.SetMainNavigationHost(host)`, which registers host signals and calls `Setup`, enables back navigation, then calls the platform `Navigate(resolution)` overload. The host displays the supplied view and tracks its model. Construct a resolution with an application view/model implementing `IViewFor`/`IRxObject`, contract, parameter and `NavigationType.New`.

## Combined

Call `ComposeWithRegistry<HomeViewModel, HomeView>` with the same host, the application host service provider, explicit model/view factories and an error handler. The registry creates and connects the pair on subscription; its observer applies the pair to the native host. Resolve the shared session/service in the model factory. The host retains the view/model navigation history; the application owns their scope. Dispose the returned subscription when the view closes. Let the Avalonia visual/application lifetime own the routed control and remove the subscription when its view deactivates. Missing UI initialization or navigation contracts are errors to handle through `onError`.

[Recipe source](Probe.CrissCross.Avalonia.Reactive/PackageProbe.cs). Source-backed API: [ViewModelRoutedViewHost](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross.Avalonia/ViewModelRoutedViewHost.cs). These methods are intended for an initialized native application; no GUI execution is claimed by the class-library compile gate.


Supply an `ISetNavigation` owner (such as the navigation window/form/shell) with a stable Name; registration must precede rendering. The owner and host names are registered as aliases.
