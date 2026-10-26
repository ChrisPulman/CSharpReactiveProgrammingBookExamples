# Primitives worked examples

The solution uses the exact Primitives 9.0.0 release. CoreOnly references the core contract without the synchronous leaf. AsyncCoreOnly references the async core contract without the async leaf. Lessons uses lean state, async publication, generated event adapters and disposable ownership. ReactiveTrack keeps System.Reactive-compatible scheduler types.

```powershell
dotnet restore Primitives.slnx --locked-mode
dotnet build Primitives.slnx --configuration Release --no-restore -warnaserror
dotnet run --project Tests/Tests.csproj --configuration Release -- --coverage --coverage-output-format cobertura
```

Eight TUnit tests verify a finite core source, filtered and rounded state, async order and cancellation, generated event detachment, idempotent disposal, the Reactive helper track and a directly consumed async-core signal. ReactiveAuditBoundary uses a controlled scheduler to verify delivery of 1 then 2 and suppression of a notification cancelled before its scheduled callback runs. State observations contain the initial 0 and the accepted 23.46 reading. Platform-specific dispatcher recipes and R3 bridge source references are in Chapter 30; those recipes do not claim execution on mobile or browser heads by this solution.
