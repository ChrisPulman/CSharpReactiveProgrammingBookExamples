# Hosting and CrissCross examples

Use stable .NET SDK 10.0.401 through this directory's global.json.

```powershell
dotnet build Hosting.slnx
dotnet run --project Hosting.Console
dotnet run --project Hosting.Persistence
dotnet run --project Hosting.Tests -- --coverage --coverage-output-format cobertura
```

The console prints:

```text
85 °C: High alarm
Bad quality
Connected=False; disconnects=1
```

The SQLite application prints `Persisted=1; status=High alarm`. It uses an in-memory database held open by a scoped context, saves a real row, reads its count, then disposes the scope before stopping the host. It registers the released SQLite extension through an explicit context factory and the log4net adapter through a deployed configuration file. It does not test Identity sign-in or a SQL Server connection.

The seven TUnit tests exercise cancellation before readiness, inclusive alarm quality, singleton start/stop ownership, registry factory resolution, unknown/duplicate navigation contracts, and the nongeneric view contract. Every assertion is awaited. They require no broker, physical device, desktop UI, or global Splat mutation. The source-revision validation reported 100% coverage of 40 lines and 8 branches in Hosting.Core. Run the coverage command above to generate a report for your checkout; compare reports from the same source revision.

`Variants` contains one lesson for each of 46 evaluated source-packable projects: 42 published release packages and 4 source-only projects. The two assembly-loading fixtures are test infrastructure; the color-picker helper and MAUI UI library have no matching release-version NuGet publication. Forty-two independent package probe projects compile against actual release packages. They deliberately use separate projects for reactive families. `CP.Extensions.Hosting.PluginService` and `.Reactive` require `net10.0-windows`; all platform probe targets follow supported assets.

Compile an individual variant with the command in its lesson. A probe references a concrete public type; it establishes API/restore compatibility and does not create a UI. Platform runtime recipes are in chapter 26. MAUI deployment, WinUI startup, WebView2 native initialization, interactive navigation, SQL Server/Identity integration, actual device shutdown/reconnect, and Native AOT publication require additional target-specific acceptance runs.

Inspect the release-pinned [Extensions.Hosting source projects](https://github.com/reactivemarbles/Extensions.Hosting/tree/239f85519e3d1b21ef5f7eb26b3e61c07caf84e4/src) and [CrissCross source projects](https://github.com/reactivemarbles/CrissCross/tree/7e731bf8835455c3a039e5e91cf0692871c0f862/src) for package IDs, target frameworks and packability. Run the variant build commands to reproduce the 42 package compatibility probes. No compatibility, analyzer, or compiler diagnostic is suppressed.

Verified release sources: Extensions.Hosting v6.1.1, commit 239f85519e3d1b21ef5f7eb26b3e61c07caf84e4; CrissCross v5.0.1, commit 7e731bf8835455c3a039e5e91cf0692871c0f862. The NuGet flat-container index was checked for every project on 2026-10-08. Source packability and release publication are recorded separately.
