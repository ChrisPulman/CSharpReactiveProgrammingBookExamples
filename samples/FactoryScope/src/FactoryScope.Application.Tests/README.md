# FactoryScope.Application.Tests

TUnit verifies online/stale counters, device filtering, active-alarm projection, restart publication, acknowledgement and UI scheduler delivery. All assertions are awaited TUnit assertions. Each test creates its own view model and sources and disposes subscriptions.

Run the complete suite from the FactoryScope directory:

```powershell
dotnet test --solution FactoryScope.slnx -c Release --coverage --coverage-output-format cobertura
```

FactoryScope.Blazor.Tests independently checks async search state transitions and manual event publication.
