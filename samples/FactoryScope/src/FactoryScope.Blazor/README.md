# FactoryScope.Blazor

This sample is a runnable Blazor teaching application showing how to use:
- ReactiveUI.Blazor
- ReactiveUI.Extensions.Async
- async-native state services using SubjectAsync
- explicit renderer updates with InvokeAsync(StateHasChanged)

Pages:
- Home page describing the sample
- Async Search page backed by a behavior-style async state service
- Async Events page backed by a streaming async event service

This sample intentionally demonstrates the recommended integration model:
use ReactiveUI.Extensions.Async in services and coordination layers, then update Blazor components through normal Blazor lifecycle and rendering patterns.

