# Services and package composition

Run these commands from this directory with the pinned .NET 10 SDK:

```powershell
dotnet build Services.slnx
dotnet run --project Pipeline/Pipeline/Pipeline.csproj
dotnet test --solution Services.slnx --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
```

The offline console sample prints `Idle`, `Loading`, `Network`, `Loading`, `Cached`. A generated Refit client calls a deterministic `HttpMessageHandler`, Akavache stores the validated typed item, and a `BehaviorSubject` publishes state. Splat composes explicit instances in an independent `InstanceGenericFirstDependencyResolver`; no global resolver or global cache is changed.

The caller serializes refresh calls. A UI subscriber should observe state on its UI scheduler. HTTP transport failures (including Refit's `ApiRequestException` wrapping `HttpRequestException`) and HTTP 503 may use an unexpired cached item. HTTP 404, invalid data, and cancellation propagate. A versioned key separates the cached model schema. The five-minute expiry applies to fallback availability, rather than avoiding all network requests.

The composition owner owns the HTTP client, cache, resolver, pipeline, and subscription. Cache awaits use `ObserveOn(TaskPoolScheduler.Default)` before `ToTask`: SQLite can emit on its dedicated native worker, and the owner's disposal must resume outside that worker. The SQLite test writes, flushes, closes, and reopens a unique database, then deletes its own temporary directory. The in-memory expiry test advances a manual clock without sleeping.

Pinned packages verified against current upstream releases on 2026-10-08: Refit 16.3.0, Splat.Core 21.0.0, Akavache.SystemTextJson.Reactive and Akavache.Sqlite3.Reactive 13.0.0. The `.Reactive` packages expose `Akavache.Reactive` namespaces and compose with System.Reactive. TUnit 1.73.5 uses Microsoft.Testing.Platform and CodeCoverage 18.12.0.

The [Variants](Variants) directory contains package-specific lessons for the wider ecosystem. The executable pipeline exercises the concrete HTTP, cache, state, and ownership boundaries; platform-specific variants require their stated application hosts.
