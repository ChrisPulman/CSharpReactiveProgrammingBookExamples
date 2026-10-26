# Extensions.Hosting.PluginLoading.Reactive.Fixture: test infrastructure: assembly loading fixture, excluded from application recipes

Version/track: source at v6.1.1; System.Reactive. Source: [src/tests/Extensions.Hosting.PluginLoading.Reactive.Fixture/Extensions.Hosting.PluginLoading.Reactive.Fixture.csproj](https://github.com/reactivemarbles/Extensions.Hosting/blob/v6.1.1/src/tests/Extensions.Hosting.PluginLoading.Reactive.Fixture/Extensions.Hosting.PluginLoading.Reactive.Fixture.csproj).

## Stand-alone exercise

This project is a test fixture. Build it in its source test solution to exercise plug-in assembly discovery; do not install it into an application.

```powershell
Use a ProjectReference to the tagged source project; no release-version NuGet command is valid.
```

The executable host in ../../Hosting.Console uses the portable contract. Run `dotnet run --project Hosting.Console` from the Hosting directory.

## Composition exercise

Test infrastructure: assembly loading fixture, excluded from application recipes. Resolve the `DeviceSession` singleton from the chapter host, map `Read(85)` to a new `ProcessValueState`, and bind the whole snapshot to a view. Keep the device host-scoped and the view subscription activation-scoped. On shutdown call and await `StopAsync`; the supplied host example prints `Connected=False; disconnects=1`.

Expected failure to handle: missing plug-in dependency or scan path; report the assembly and keep the host from silently claiming readiness.

Package-specific contract: `see source project`. Treat this compile probe as API evidence; it is not a claim of device, database, browser, or platform integration testing.

Source-only boundary: no matching release version was present in the NuGet flat-container index on 2026-10-08. The source project can produce a package; this does not establish a published artifact.
