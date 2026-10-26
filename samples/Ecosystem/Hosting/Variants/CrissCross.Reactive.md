# CrissCross.Reactive: register factories and execute navigation

Version: 5.0.1. Track: System.Reactive compatibility.

## Standalone

Call `PackageProbe.RegisterAndNavigate<HomeViewModel, HomeView>` with a service provider, factories and an observer. The view model must implement `CrissCross.Reactive.IRxObject`; the view must implement `ReactiveUI.IViewFor<HomeViewModel>`. The returned subscription executes the registered factories, sets `HomeView.ViewModel`, and sends the resolved pair to the observer. Use `RxObject` for a concrete application view model. Handle observer errors such as an unknown contract or cancellation.

## Combined

Pass the application host service provider as `services`. The factories can resolve host-owned services and compose those services into the view model. In the observer `OnNext`, pass a `NavigationResolution` to the matching CrissCross platform host `Navigate` method. Run that step on the initialized UI thread. Keep the view and view model owned by the application scope; dispose the returned subscription when the view closes. Resolution alone does not start a window or device.

[Recipe source](Probe.CrissCross.Reactive/PackageProbe.cs). API evidence: [NavigationRegistry](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross/Navigation/NavigationRegistry.cs), [IBidirectionalNavigator](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross/Navigation/IBidirectionalNavigator.cs).

