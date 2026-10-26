# FactoryScope companion samples

FactoryScope is a runnable teaching solution for reactive state, collection projections, command publication, hosted services, and async-native Blazor state. It uses .NET SDK 10.0.401, C# 14, ReactiveUI 26.0.1, ReactiveUI.Primitives 9.0.0, DynamicData 9.4.33 and System.Reactive 7.0.0. Dependencies are pinned in project files and packages.lock.json.

From this directory:

```powershell
dotnet restore FactoryScope.slnx --locked-mode
dotnet build FactoryScope.slnx -c Release
dotnet test --solution FactoryScope.slnx -c Release --coverage --coverage-output-format cobertura
```

The global.json selects Microsoft.Testing.Platform. Both test projects use TUnit 1.72.10 and await TUnit assertions. TreatWarningsAsErrors is enabled for the entire solution.

## Run the teaching applications

```powershell
dotnet run --project src/FactoryScope.Simulator -c Release -- --demo-seconds 7
dotnet run --project src/FactoryScope.Edge -c Release -- --demo-seconds 7
dotnet run --project src/FactoryScope.Dashboard.Wpf -c Release
dotnet run --project src/FactoryScope.Blazor -c Release --no-launch-profile -- --urls http://localhost:5176
```

The bounded simulator and edge commands emit telemetry every second, emit an alarm after five seconds, and exit normally. Omit --demo-seconds for interactive operation. Stop Edge with Ctrl+C; stop Simulator with Enter.

The WPF dashboard requires Windows. Wait for three simulated devices, type sim-2 in the filter, and inspect the single matching row. Restart publishes a simulated command to the console logger. Active alarms arrive every five seconds; Acknowledge publishes the command and clears the matching active projection. The application injects a dispatcher scheduler into the view model, so background telemetry reaches bound collections on the UI thread. Closing the app disposes the dependency-injection container and its view model subscriptions.

For Blazor, open http://localhost:5176/search, enter a query, and click Search to see the loading and completed states and three results. Open /events and click Start Simulation to see streamed heartbeat events. Both pages dispose their subscriptions. The events page retains the most recent 20 events.

## Project responsibilities

- Domain: telemetry, health and alarm records and clock contract.
- Application: observable telemetry and command contracts, dashboard projections and commands.
- Infrastructure: simulated sources, clock and console command publisher.
- Dashboard.Wpf: operator UI, dispatcher scheduling and application lifetime.
- Edge: hosted gateway, structured logs and telemetry/alarm counters.
- Simulator: console demonstration of observable sources.
- Blazor: async search state and event services with interactive pages.
- Application.Tests and Blazor.Tests: TUnit checks for projections, filtering, commands, UI scheduling and async state/event publication.

## Teaching scope

The transports and command publisher are simulated. No PLC hardware, broker, authentication, command authorization, durable store or industrial safety interlock is configured. Protocol-specific and production integration designs in the book are exercises built on these contracts. A running simulation demonstrates the application and stream mechanics; it does not validate a real plant deployment.

The solution builds all nine projects. The automated suite checks focused application behavior; UI behavior and the simulator/hosted gateway also need runtime verification. The test commands above reproduce the automated checks; simulator results do not establish physical-device or native UI correctness.
