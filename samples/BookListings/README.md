# Book listing companion

The 104 manuscript listings map to the source and behavior checks below. Run commands from this directory. The local global.json selects stable .NET SDK 10.0.401 and Microsoft.Testing.Platform.

```powershell
dotnet restore BookListings.slnx --locked-mode
dotnet build BookListings.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution BookListings.slnx --configuration Release --max-parallel-test-modules 1
```

Package lock files preserve the dependency graph used for validation. Hardware commissioning remains separate from simulator, loopback, and injected read-seam checks; individual evidence records describe the executed scope.

The generated Refit console client was built and executed as a managed application. An earlier Native AOT toolchain probe reached the native linker step but could not finish because this machine lacks the Windows C++ linker/Desktop development with C++ workload. Native execution is unverified. The exact attempt is recorded in [aot-validation.json](Group01/GeneratedClient.Aot/aot-validation.json); compile-time generation and managed execution do not establish Native AOT compatibility for WPF or Blazor.

## Group 01: listings 1–26

| Listing | Teaching example | Source | Behavior check |
| --- | --- | --- | --- |
| 1 | Sample code | [BeginnerStreams.cs](Group01/Core/BeginnerStreams.cs) | `BeginnerStreamsTests.Listing1_FiniteAlarmEmits90And95` |
| 2 | Sample code | [BeginnerStreams.cs](Group01/Core/BeginnerStreams.cs) | `BeginnerStreamsTests.Listing2_FiniteDebounceEmitsReactive` |
| 3 | Sample code | [BeginnerStreams.cs](Group01/Core/BeginnerStreams.cs) | `BeginnerStreamsTests.Listing3_ConnectedTimerEmitsBothTicksToBothSubscribers` |
| 4 | Sample code: a small but idiomatic view model | [Listing4.cs](Group01/Core/Listing4.cs) | `Listing4_SaveGateTracksState` |
| 5 | Sample code: command availability and async workflow | [Listing5.cs](Group01/Core/Listing5.cs) | `Listing5_AsyncCommandShowsBusyAndSuccess` |
| 6 | Sample code: debounced remote validation | [Listing6.cs](Group01/Core/Listing6.cs) | `RegistrationViewModelTests.Listing6_SwitchCancelsStaleValidation; RegistrationViewModelTests.Listing6_InnerFailureIsReportedAndNextNameIsValidated` |
| 7 | Sample code: correct view activation | [Program.cs](Group01/Views/Program.cs) | `Listings7And20_BindBothDirectionsAndDetachOnUnload` |
| 8 | Sample code: service-level ownership | [Listing8.cs](Group01/Core/Listing8.cs) | `Listing8_DisposalUnsubscribes` |
| 9 | Sample code: simple routing shell | [Listing9.cs](Group01/Core/Listing9.cs) | `Listing9_RouteNavigates; Listing9_DisposalDetachesRoutingCommandState` |
| 10 | Sample code: composition-root registration concept | [Composition.cs](Group01/Core/Composition.cs) | `Listing10_CompositionResolvesSingleton; Listing10_ResolverRemainsAliveUntilOwnerDisposes` |
| 11 | Sample code: live device list | [Collections.cs](Group01/Core/Collections.cs) | `Listing11_OnlineProjectionFiltersAndSorts` |
| 12 | Sample code: transforming to child view models with disposal | [Collections.cs](Group01/Core/Collections.cs) | `Listing12_RemovedRowsAreDisposed` |
| 13 | Current Refit and Akavache source baseline | [Listings.cs](Group01/Cache/Listings.cs) | `GeneratedDeviceClient` |
| 14 | Current Refit and Akavache source baseline | [Listings.cs](Group01/Cache/Listings.cs) | `MemoryCacheAndCatalogRefresh` |
| 15 | Sample code: typed HTTP boundary with Refit | [Listings.cs](Group01/Cache/Listings.cs) | `MemoryCacheAndCatalogRefresh` |
| 16 | Sample code: modern Akavache setup | [Listings.cs](Group01/Cache/Listings.cs) | `SplatSqliteInitialization; SqliteCachePersistsAcrossInstances` |
| 17 | Sample code: repository with stale-while-revalidate idea | [Listings.cs](Group01/Cache/Listings.cs) | `MemoryCacheAndCatalogRefresh` |
| 18 | R3 and R3Async bridge generation | [Listing18.cs](Group01/Primitives/Listing18.cs) | `Listing18_BridgesBothDirections` |
| 19 | Sample code: generator-based view model | [Listing19.cs](Group01/Core/Listing19.cs) | `Listing19_GeneratedCommandClearsDirtyFlag` |
| 20 | Sample code: why generated bindings are conceptually useful | [Program.cs](Group01/Views/Program.cs) | `Listing20_ReleasedGeneratorEmitsTypedWpfInterceptor; Listings7And20_BindBothDirectionsAndDetachOnUnload` |
| 21 | System.Reactive | [Streams.cs](Group01/Core/Streams.cs) | `Listing21_EvenRange` |
| 22 | ReactiveUI.Primitives | [Listing22.cs](Group01/Primitives/Listing22.cs) | `Listing22_EmitsEvenValues` |
| 23 | System.Reactive | [Streams.cs](Group01/Core/Streams.cs) | `Listing23_SubjectTerminates` |
| 24 | ReactiveUI.Primitives | [Listing24.cs](Group01/Primitives/Listing24.cs) | `Listing24_Emits42` |
| 25 | Example 3 - Current State | [Listing25.cs](Group01/Primitives/Listing25.cs) | `Listing25_EmitsAndRetainsCurrentState` |
| 26 | Example 4 - Commands Without UI Coupling | [Listing26.cs](Group01/Primitives/Listing26.cs) | `Listing26_SavesAndPublishesResult` |

Exact package references:

| Project | Package | Version |
| --- | --- | --- |
| `Group01/Cache/Cache.csproj` | `Akavache` | `13.0.0` |
| `Group01/Cache/Cache.csproj` | `Akavache.Sqlite3` | `13.0.0` |
| `Group01/Cache/Cache.csproj` | `Akavache.SystemTextJson` | `13.0.0` |
| `Group01/Cache/Cache.csproj` | `Refit` | `16.3.0` |
| `Group01/Cache/Cache.csproj` | `TUnit` | `1.72.10` |
| `Group01/Core/Core.csproj` | `ReactiveUI.Reactive` | `26.0.1` |
| `Group01/Core/Core.csproj` | `ReactiveUI.SourceGenerators` | `4.2.0` |
| `Group01/Core/Core.csproj` | `System.Reactive` | `7.0.0` |
| `Group01/Core/Core.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group01/Core/Core.csproj` | `DynamicData` | `9.4.33` |
| `Group01/Core/Core.csproj` | `TUnit` | `1.72.10` |
| `Group01/Core/Core.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group01/GeneratedClient.Aot/GeneratedClient.Aot.csproj` | `Refit` | `16.3.0` |
| `Group01/Primitives/Primitives.csproj` | `ReactiveUI.Primitives` | `9.0.0` |
| `Group01/Primitives/Primitives.csproj` | `ReactiveUI.Primitives.R3Bridge.Generator` | `9.0.0` |
| `Group01/Primitives/Primitives.csproj` | `R3` | `1.3.1` |
| `Group01/Primitives/Primitives.csproj` | `TUnit` | `1.72.10` |
| `Group01/Primitives/Primitives.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group01/Views/Views.csproj` | `ReactiveUI.Wpf.Reactive` | `26.0.1` |
| `Group01/Views/Views.csproj` | `ReactiveUI.Binding.Reactive` | `9.1.0` |
| `Group01/Views.Tests/Views.Tests.csproj` | `TUnit` | `1.72.10` |

Run the group's behavior checks:

```powershell
dotnet run --project Group01/Cache/Cache.csproj --configuration Release
dotnet run --project Group01/Core/Core.csproj --configuration Release
dotnet run --project Group01/Primitives/Primitives.csproj --configuration Release
dotnet run --project Group01/Views.Tests/Views.Tests.csproj --configuration Release
```


## Group 02: listings 27–52

| Listing | Teaching example | Source | Behavior check |
| --- | --- | --- | --- |
| 27 | Example 5 - Async Observers | [AsyncObservers.cs](Group02/Primitives/AsyncObservers.cs) | `AsyncObservers_PersistsBeforeReturning` |
| 28 | Example 5 - Async Observers | [AsyncObservers.cs](Group02/Primitives/AsyncObservers.cs) | `AsyncObservers_PersistsBeforeReturning` |
| 29 | Sequencers and UI Boundaries | [AsyncObservers.cs](Group02/Primitives/AsyncObservers.cs) | `UiSequencing_RefreshesOnInjectedSequencer` |
| 30 | 11.3 Low-allocation synchronous signals | [Listing30.cs](Group02/Primitives/Listing30.cs) | `TemperatureBus_FiltersImpossibleTemperatureAndConverts` |
| 31 | 11.4 Current state with StateSignal<T> | [Listing31.cs](Group02/Primitives/Listing31.cs) | `DeviceStatus_UpdatesCurrent` |
| 32 | 11.5 Async-native observation | [AsyncObservers.cs](Group02/Primitives/AsyncObservers.cs) | `ReadingIngestService_FiltersPoorQuality` |
| 33 | 11.6 Blazor renderer sequencing | [Telemetry.razor](Group02/Primitives/Telemetry.razor) | `Telemetry_RendersInitialReading` |
| 34 | 11.7 Service helper operators | [SnapshotPipeline.cs](Group02/Primitives/SnapshotPipeline.cs) | `SnapshotPipeline_FiltersBadChangesAndEmitsFreshSnapshot` |
| 35 | Sample code: virtual-time test idea | [VirtualTime.cs](Group02/State/VirtualTime.cs) | `Throttle_QuietWindow_EmitsLastInputAtExactTimes` |
| 36 | Sample code: open state and buffered character batches | [Listing36.cs](Group02/Industrial/Listing36.cs) | `Listing36_LoopbackReception` |
| 37 | Sample code: conceptual stale-state pipeline | [VirtualTime.cs](Group02/State/VirtualTime.cs) | `Freshness_NewerHeartbeat_CancelsOldExpiry` |
| 38 | Sample code: outgoing and incoming MQTT streams | [Listing38.cs](Group02/Industrial/Listing38.cs) | `Listing38_MqttWildcardDelivery` |
| 39 | Sample code: S7 observation with sampling and deduplication | [Listing39.cs](Group02/Industrial/S7/Listing39.cs) | `Listing39_S7ProtocolRoundtrip` |
| 40 | Sample code: Modbus conceptual polling boundary | [Listing40.cs](Group02/Industrial/Listing40.cs) | `Listing40_ModbusDeduplication` |
| 41 | Sample code: structured state observation with HashTableRx | [Listing41.cs](Group02/Industrial/Listing41.cs) | `Listing41_HierarchicalObservation` |
| 42 | Expose observables, keep mutable signals private | [Listing42.cs](Group02/Primitives/Listing42.cs) | `TemperatureFeed_PublishesAndRejectsAfterDisposal` |
| 43 | Case study 1: industrial monitoring cell | [DeviceStateStore.cs](Group02/State/DeviceStateStore.cs) | `ApplyBatch_UpdatedIdentity_PublishesOneAtomicChangeSet` |
| 44 | 20.2 Current ReactiveUI Startup Policy | [Startup.cs](Group02/ReactiveUI/Wpf/Startup.cs) | `Startup_RegistersScreenSingleton` |
| 45 | 20.2 Current ReactiveUI Startup Policy | [BlazorStartup.cs](Group02/ReactiveUI/Blazor/BlazorStartup.cs) | `Startup_SearchRoute_RendersReactiveComponent` |
| 46 | 20.3 Commands, Derived State and Generated Boilerplate | [SearchViewModel.cs](Group02/ReactiveUI/SearchViewModel.cs) | `Search_ValidQuery_PublishesResults;Search_Failure_ReportsErrorAndCanRetry` |
| 47 | 20.3 Commands, Derived State and Generated Boilerplate | [GeneratedSearchViewModel.cs](Group02/ReactiveUI/GeneratedSearchViewModel.cs) | `GeneratedCommand_ValidQuery_UsesGeneratedProperty` |
| 48 | 20.4 Compile-Time Binding for AOT and Trimming | [BindingExample.cs](Group02/ReactiveUI/BindingExample.cs) | `Binding_NameAndNestedCity_FollowsUpdatesAndDisposes` |
| 49 | 20.5 ReactiveUI.Blazor Renderer Boundaries | [Search.razor](Group02/ReactiveUI/Blazor/Search.razor) | `Results_AsyncStream_UpdatesOnRendererAndUnsubscribesOnDispose;Startup_SearchRoute_RendersReactiveComponent` |
| 50 | 20.6 ReactiveUI.Primitives.Async and extension helpers | [AsyncObservers.cs](Group02/Primitives/AsyncObservers.cs) | `AsyncObservers_WritesBeforeAudit` |
| 51 | 20.7 DynamicData as the Current-State Engine | [DevicesViewModel.cs](Group02/ReactiveUI/DevicesViewModel.cs) | `Snapshot_FiltersSortsReplacesAndDisposesRows` |
| 52 | 20.8 ReactiveList, QuaternaryList and QuaternaryDictionary | [Listing52.cs](Group02/Industrial/Listing52.cs) | `Listing52_SecondaryIndexesMoveOnUpdate` |

Exact package references:

| Project | Package | Version |
| --- | --- | --- |
| `Group02/Industrial/Industrial.csproj` | `HashTableRx` | `4.1.0` |
| `Group02/Industrial/Industrial.csproj` | `IoT-Driver.SerialPortRx.Reactive` | `2.0.0` |
| `Group02/Industrial/Industrial.csproj` | `MQTTnet.Rx.Client` | `5.2.0` |
| `Group02/Industrial/Industrial.csproj` | `MQTTnet.Server` | `5.2.0.1603` |
| `Group02/Industrial/Industrial.csproj` | `IoT-Driver.ModbusRx.Reactive` | `2.0.0` |
| `Group02/Industrial/Industrial.csproj` | `ReactiveList` | `5.5.0` |
| `Group02/Industrial/Industrial.csproj` | `ReactiveList.Reactive` | `5.5.0` |
| `Group02/Industrial/Industrial.csproj` | `TUnit` | `1.72.10` |
| `Group02/Industrial/Industrial.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group02/Industrial/S7/BookListing39.csproj` | `IoT-Driver.S7PlcRx.Reactive` | `2.0.0` |
| `Group02/Industrial/S7/BookListing39.csproj` | `TUnit` | `1.72.10` |
| `Group02/Industrial/S7/BookListing39.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group02/Primitives/Primitives.csproj` | `ReactiveUI.Primitives` | `9.0.0` |
| `Group02/Primitives/Primitives.csproj` | `ReactiveUI.Primitives.Async` | `9.0.0` |
| `Group02/Primitives/Primitives.csproj` | `ReactiveUI.Primitives.Blazor` | `9.0.0` |
| `Group02/Primitives/Primitives.csproj` | `ReactiveUI.Primitives.Reactive` | `9.0.0` |
| `Group02/Primitives/Primitives.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group02/Primitives/Tests/Primitives.Tests.csproj` | `TUnit` | `1.72.10` |
| `Group02/Primitives/Tests/Primitives.Tests.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group02/ReactiveUI/Blazor/ReactiveUI.Blazor.Listings.csproj` | `ReactiveUI.Blazor` | `26.0.1` |
| `Group02/ReactiveUI/Blazor/ReactiveUI.Blazor.Listings.csproj` | `ReactiveUI.Primitives.Async` | `9.0.0` |
| `Group02/ReactiveUI/Blazor/Tests/ReactiveUI.Blazor.Listings.Tests.csproj` | `TUnit` | `1.72.10` |
| `Group02/ReactiveUI/Blazor/Tests/ReactiveUI.Blazor.Listings.Tests.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group02/ReactiveUI/ReactiveUI.Listings.csproj` | `ReactiveUI.Reactive` | `26.0.1` |
| `Group02/ReactiveUI/ReactiveUI.Listings.csproj` | `ReactiveUI.Binding.Reactive` | `9.1.0` |
| `Group02/ReactiveUI/ReactiveUI.Listings.csproj` | `ReactiveUI.SourceGenerators` | `4.2.0` |
| `Group02/ReactiveUI/ReactiveUI.Listings.csproj` | `DynamicData` | `9.4.33` |
| `Group02/ReactiveUI/Tests/ReactiveUI.Listings.Tests.csproj` | `TUnit` | `1.72.10` |
| `Group02/ReactiveUI/Tests/ReactiveUI.Listings.Tests.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group02/ReactiveUI/Wpf/ReactiveUI.Wpf.Listings.csproj` | `ReactiveUI.Wpf` | `26.0.1` |
| `Group02/ReactiveUI/Wpf/Tests/ReactiveUI.Wpf.Listings.Tests.csproj` | `TUnit` | `1.72.10` |
| `Group02/ReactiveUI/Wpf/Tests/ReactiveUI.Wpf.Listings.Tests.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group02/State/State.csproj` | `DynamicData` | `9.4.33` |
| `Group02/State/State.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group02/State/State.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group02/State/State.csproj` | `TUnit` | `1.72.10` |

Run the group's behavior checks:

```powershell
dotnet run --project Group02/Industrial/Industrial.csproj --configuration Release
dotnet run --project Group02/Industrial/S7/BookListing39.csproj --configuration Release
dotnet run --project Group02/Primitives/Tests/Primitives.Tests.csproj --configuration Release
dotnet run --project Group02/ReactiveUI/Blazor/Tests/ReactiveUI.Blazor.Listings.Tests.csproj --configuration Release
dotnet run --project Group02/ReactiveUI/Tests/ReactiveUI.Listings.Tests.csproj --configuration Release
dotnet run --project Group02/ReactiveUI/Wpf/Tests/ReactiveUI.Wpf.Listings.Tests.csproj --configuration Release
dotnet run --project Group02/State/State.csproj --configuration Release
```


## Group 03: listings 53–78

| Listing | Teaching example | Source | Behavior check |
| --- | --- | --- | --- |
| 53 | 20.8 ReactiveList, QuaternaryList and QuaternaryDictionary | [Listings.cs](Group03/Industrial/Listings.cs) | `Listing53_RetainsRecentSamples` |
| 54 | 20.9 Industrial OT / IoT Patterns | [Listings.cs](Group03/Industrial/Listings.cs) | `Listing54_ActualS7DriverObservesManagedSimulator; Listing54_CachesAlarmTransitions; Listing54_IgnoresMissingTemperature` |
| 55 | 20.9 Industrial OT / IoT Patterns | [Listings.cs](Group03/Industrial/Listings.cs) | `Listing55_ActualS7DriverWritesAndObservesAcknowledgement; Listing55_ObservesSynchronousAcknowledgement; Listing55_TimesOutUnacknowledgedCommand; Listing55_IgnoresMissingAndNonmatchingAcknowledgements` |
| 56 | 20.10 MQTTnet.Rx Edge Publication | [ListingsTests.cs](Group03/Industrial/ListingsTests.cs) | `Listing56_PublishesAlarmToLocalBroker` |
| 57 | 21.3 ReactiveUI Startup in Current Applications | [Startup.cs](Group03/UI/Platforms/Startup.cs) | `Listing57_Wpf_startup_configures_builder` |
| 58 | 21.4 ReactiveUI.Blazor for Low-Allocation Screens | [AlarmPanel.cs](Group03/UI/Platforms/AlarmPanel.cs) | `Listing58_Blazor_renders_reactive_alarm_state` |
| 59 | 21.5 CrissCross Shells and Navigation | [ShellViewModel.cs](Group03/UI/Platforms/Navigation/ShellViewModel.cs) | `Listing59_CrissCross_command_navigates_host` |
| 60 | 21.6 Source Generators and Binding | [Listing60.cs](Group03/UI/Core/Library/Listing60.cs) | `Listing60_GeneratedPropertiesAndComputedStatus` |
| 61 | 21.7 DynamicData for Bounded Live State | [Listing61.cs](Group03/UI/Core/Library/Listing61.cs) | `Listing61_LiveRowsAndBoundedExpiry` |
| 62 | 21.8 Refit as a Reactive Service Boundary | [Listing62.cs](Group03/UI/Core/Library/Listing62.cs) | `Listing62_RefitSuccessRejectionAndMalformedContent` |
| 63 | 21.9 Akavache v12 Cache Policy | [Listing63.cs](Group03/UI/Core/Library/Listing63.cs) | `Listing63_SqliteCacheHitAndInvalidate` |
| 64 | 21.10 ReactiveUI.Primitives.Async and extension alignment | [Listing64.cs](Group03/UI/Core/Library/Listing64.cs) | `Listing64_ViewDisposalDetachesLeanSignalAdapter` |
| 65 | 21.11 Validation as Reactive State | [Listing65.cs](Group03/UI/Validation/Library/Listing65.cs) | `Listing65_ReactiveValidationTransitions` |
| 66 | 21.13 Direct PLC-to-MQTT Composition | [Listing66.cs](Group03/Streams/Listing66.cs) | `Listing66_PropagatesSourceFailure; Listing66_PublishesSampledValidTemperatureToBroker; Listing66_RealS7DriverPublishesSimulatorTemperature` |
| 67 | 21.14 ReactiveList and Quaternary Indexes | [Listing67.cs](Group03/Streams/Listing67.cs) | `Listing67_IndexesAndLiveViewFollowSiteChanges` |
| 68 | 21.15 Testing and Diagnostics | [FreshnessTests.cs](Group03/Streams/FreshnessTests.cs) | `FreshnessTurnsFalseAfterSilence; Listing68_HeartbeatResetsTimeoutAndErrorsPropagate` |
| 69 | 22.1 Memory Heaps and Stack | [Listing69.cs](Group03/Streams/Listing69.cs) | `Listing69_FiltersTemperaturesAndStopsAfterDisposal` |
| 70 | 22.2 Stack Allocation | [Listing70.cs](Group03/Streams/Listing70.cs) | `Listing70_ReadsBigEndianAndDropsMissingOrZeroIds` |
| 71 | 22.3 Heap Allocation | [Listing71.cs](Group03/Streams/Listing71.cs) | `Listing71_DeduplicatesBeforeAllocatingRows` |
| 72 | 22.4 Value Types and Reference Types | [Listing72.cs](Group03/Streams/Listing72.cs) | `Listing72_ValueReadingsUpdateReactiveReferenceState` |
| 73 | 22.5 Stack and Heap Interactions | [Listing73.cs](Group03/Streams/Listing73.cs) | `Listing73_ParsesMemorySynchronouslyWithoutRetainingSpan` |
| 74 | 22.6 Performance Implications | [Listing74.cs](Group03/Streams/Listing74.cs) | `Listing74_FiltersAndSchedulesDeduplicatedSummaries` |
| 75 | 22.7 Allocation Mechanics in Rx Sources | [Listing75.cs](Group03/Streams/Listing75.cs) | `Listing75_ReadsToCompletionAndReleasesFile` |
| 76 | 22.8A Reactive Allocation Hot-Path Rules | [Listing76.cs](Group03/Streams/Listing76.cs) | `Listing76_SharesParsingAndDisconnectsLastSubscriber` |
| 77 | 22.9 Object Pooling | [Listing77.cs](Group03/Streams/Listing77.cs) | `Listing77_ReturnsClearedBufferOnSuccessAndFailure` |
| 78 | 22.10 Optimising Data Structures | [Listing78.cs](Group03/Streams/Listing78.cs) | `Listing78_FiltersSortsUpdatesAndDisposesRows` |

Exact package references:

| Project | Package | Version |
| --- | --- | --- |
| `Group03/Industrial/Core/Industrial.Core.csproj` | `ReactiveList.Reactive` | `5.5.0` |
| `Group03/Industrial/Core/Industrial.Core.csproj` | `IoT-Driver.S7PlcRx.Reactive` | `2.0.0` |
| `Group03/Industrial/Industrial.csproj` | `ReactiveList.Reactive` | `5.5.0` |
| `Group03/Industrial/Industrial.csproj` | `IoT-Driver.S7PlcRx.Reactive` | `2.0.0` |
| `Group03/Industrial/Industrial.csproj` | `MQTTnet.Rx.Client` | `5.2.0` |
| `Group03/Industrial/Industrial.csproj` | `MQTTnet.Server` | `5.2.0.1603` |
| `Group03/Industrial/Industrial.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group03/Industrial/Industrial.csproj` | `TUnit` | `1.72.10` |
| `Group03/Industrial/Industrial.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group03/Streams/Production/Streams.Core.csproj` | `System.Reactive` | `7.0.0` |
| `Group03/Streams/Production/Streams.Core.csproj` | `DynamicData` | `9.4.33` |
| `Group03/Streams/Production/Streams.Core.csproj` | `ReactiveList.Reactive` | `5.5.0` |
| `Group03/Streams/Production/Streams.Core.csproj` | `ReactiveUI.Reactive` | `26.0.1` |
| `Group03/Streams/Production/Streams.Core.csproj` | `ReactiveUI.SourceGenerators` | `4.2.0` |
| `Group03/Streams/Production/Streams.Core.csproj` | `IoT-Driver.S7PlcRx.Reactive` | `2.0.0` |
| `Group03/Streams/Production/Streams.Core.csproj` | `MQTTnet.Rx.Client` | `5.2.0` |
| `Group03/Streams/Streams.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group03/Streams/Streams.csproj` | `MQTTnet.Server` | `5.2.0.1603` |
| `Group03/Streams/Streams.csproj` | `TUnit` | `1.72.10` |
| `Group03/Streams/Streams.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group03/UI/Core/Core.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group03/UI/Core/Core.csproj` | `TUnit` | `1.72.10` |
| `Group03/UI/Core/Core.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group03/UI/Core/Library/UiCore.csproj` | `ReactiveUI.Reactive` | `26.0.1` |
| `Group03/UI/Core/Library/UiCore.csproj` | `ReactiveUI.SourceGenerators` | `4.2.0` |
| `Group03/UI/Core/Library/UiCore.csproj` | `ReactiveUI.Binding.Reactive` | `9.1.0` |
| `Group03/UI/Core/Library/UiCore.csproj` | `DynamicData` | `9.4.33` |
| `Group03/UI/Core/Library/UiCore.csproj` | `Refit` | `16.3.0` |
| `Group03/UI/Core/Library/UiCore.csproj` | `Akavache.Sqlite3` | `13.0.0` |
| `Group03/UI/Core/Library/UiCore.csproj` | `Akavache.SystemTextJson` | `13.0.0` |
| `Group03/UI/Platforms/Navigation/Navigation.csproj` | `TUnit` | `1.72.10` |
| `Group03/UI/Platforms/Navigation/Sample/NavigationSample.csproj` | `CrissCross.WPF.Reactive` | `5.0.1` |
| `Group03/UI/Platforms/Platforms.csproj` | `TUnit` | `1.72.10` |
| `Group03/UI/Platforms/Platforms.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group03/UI/Platforms/Sample/PlatformSample.csproj` | `ReactiveUI.WPF` | `26.0.1` |
| `Group03/UI/Platforms/Sample/PlatformSample.csproj` | `ReactiveUI.Blazor` | `26.0.1` |
| `Group03/UI/Platforms/Sample/PlatformSample.csproj` | `System.Reactive` | `7.0.0` |
| `Group03/UI/Validation/Library/UiValidation.csproj` | `ReactiveUI.Validation` | `8.1.0` |
| `Group03/UI/Validation/Library/UiValidation.csproj` | `ReactiveUI.SourceGenerators` | `4.2.0` |
| `Group03/UI/Validation/Validation.csproj` | `TUnit` | `1.72.10` |
| `Group03/UI/Validation/Validation.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |

Run the group's behavior checks:

```powershell
dotnet run --project Group03/Industrial/Industrial.csproj --configuration Release
dotnet run --project Group03/Streams/Streams.csproj --configuration Release
dotnet run --project Group03/UI/Core/Core.csproj --configuration Release
dotnet run --project Group03/UI/Platforms/Navigation/Navigation.csproj --configuration Release
dotnet run --project Group03/UI/Platforms/Platforms.csproj --configuration Release
dotnet run --project Group03/UI/Validation/Validation.csproj --configuration Release
```


## Group 04: listings 79–104

| Listing | Teaching example | Source | Behavior check |
| --- | --- | --- | --- |
| 79 | 22.11 Avoiding Boxing and Unboxing | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing79` |
| 80 | 22.12 Leveraging Span<T> and Memory<T> | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing80` |
| 81 | 22.13 Garbage Collection | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing81` |
| 82 | 22.14 Unmanaged Memory Usage | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing82` |
| 83 | 22.15 Asynchronous Programming Optimisations | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing83` |
| 84 | 22.16 Minimising Memory Leaks | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing84` |
| 85 | 22.17 Resource Contention | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing85` |
| 86 | 22.18 Implementing IDisposable | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing86` |
| 87 | 22.19 Weak References and Events | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing87` |
| 88 | 22.20 Unsubscribing from Events | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing88` |
| 89 | 22.21 Avoiding Capturing Unnecessary References | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing89` |
| 90 | 22.22 Synchronisation Primitives | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing90` |
| 91 | 22.23 Asynchronous Resource Management | [ResourceListings.cs](Group04/Resources/ResourceListings.cs) | `ResourceListingsTests.Listing91` |
| 92 | 22.24 Efficient Collections | [Listing92.cs](Group04/Collections/Listing92.cs) | `Listing92_SecondaryIndexTracksReplacement` |
| 93 | 22.25 Algorithm Design | [Listing93.cs](Group04/Collections/Listing93.cs) | `Listing93_AccumulatesWithoutRetainingSamples` |
| 94 | 22.26 Large Object Heap Optimisation | [Listing94.cs](Group04/Collections/Listing94.cs) | `Listing94_SlicesSharePayloadAndPreserveTail` |
| 95 | 22.27 Memory Mapped Files | [Listing95.cs](Group04/Collections/Listing95.cs) | `Listing95_UsingReadsAndReleasesMapping` |
| 96 | 22.28 GC Tuning | [Listing96.cs](Group04/Collections/Listing96.cs) | `Listing96_RestoresLatencyAfterFailure` |
| 97 | 22.29 Compression of In-Memory Data | [Listing97.cs](Group04/Collections/Listing97.cs) | `Listing97_CompressedFilesRoundTrip` |
| 98 | 22.30 Fragmentation | [Listing98.cs](Group04/Collections/Listing98.cs) | `Listing98_CompactOnceResetsAfterCollection` |
| 99 | 22.31 ReactiveUI Resource Ownership | [SearchViewModel.cs](Group04/Search/SearchViewModel.cs) | `Listing099_ActivationOwnsDebouncedSearch` |
| 100 | 23.2 ReactiveUI.Primitives package selection | [Listing100.cs](Group04/Boundaries/Listing100.cs) | `Changes_ThroughBclBoundary_IncludeInsertAndUpdate` |
| 101 | 23.3 DynamicData with Primitives boundaries | [Listing101.cs](Group04/Collections/Listing101.cs) | `Listing101_FiltersSortsReplacesAndDisposesRows` |
| 102 | 23.4 CrissCross UI composition | [Listing102.cs](Group04/Boundaries/Listing102.cs) | `Registry_ResolvesRegisteredViewModelAndView` |
| 103 | 23.5 ReactiveList V5 and quaternary collections | [Listing103.cs](Group04/Boundaries/Listing103.cs) | `Upsert_UpdatesValueAndAreaMembership` |
| 104 | 23.6 Industrial OT and IoT driver patterns | [Listing104.cs](Group04/Boundaries/Listing104.cs) | `Polling_PublishesReadAndDisposalCancelsPendingDelay; ReadFailure_IsPropagatedDuringDisposal` |

Exact package references:

| Project | Package | Version |
| --- | --- | --- |
| `Group04/Boundaries/Boundaries.csproj` | `ReactiveUI.Primitives` | `9.0.0` |
| `Group04/Boundaries/Boundaries.csproj` | `ReactiveUI.Primitives.Async` | `9.0.0` |
| `Group04/Boundaries/Boundaries.csproj` | `ReactiveList` | `5.5.0` |
| `Group04/Boundaries/Boundaries.csproj` | `CrissCross` | `5.0.1` |
| `Group04/Boundaries/Boundaries.csproj` | `ReactiveUI.Primitives.Reactive` | `9.0.0` |
| `Group04/Boundaries/Boundaries.csproj` | `DynamicData` | `9.4.33` |
| `Group04/Boundaries/Boundaries.csproj` | `Microsoft.Extensions.DependencyInjection` | `10.0.12` |
| `Group04/Boundaries/Boundaries.csproj` | `TUnit` | `1.72.10` |
| `Group04/Boundaries/Boundaries.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group04/Collections/Collections.csproj` | `ReactiveList` | `5.5.0` |
| `Group04/Collections/Collections.csproj` | `ReactiveList.Reactive` | `5.5.0` |
| `Group04/Collections/Collections.csproj` | `DynamicData` | `9.4.33` |
| `Group04/Collections/Collections.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group04/Collections/Collections.csproj` | `TUnit` | `1.72.10` |
| `Group04/Resources/Resources.csproj` | `ReactiveUI.Wpf.Reactive` | `26.0.1` |
| `Group04/Resources/Resources.csproj` | `DynamicData` | `9.4.33` |
| `Group04/Resources/Resources.csproj` | `TUnit` | `1.72.10` |
| `Group04/Resources/Resources.csproj` | `Microsoft.Testing.Extensions.CodeCoverage` | `18.11.2` |
| `Group04/Search/Search.csproj` | `ReactiveUI.Reactive` | `26.0.1` |
| `Group04/Search/Search.csproj` | `ReactiveUI.SourceGenerators` | `4.2.0` |
| `Group04/Search/Search.csproj` | `Microsoft.Reactive.Testing` | `7.0.0` |
| `Group04/Search/Search.csproj` | `TUnit` | `1.72.10` |

Run the group's behavior checks:

```powershell
dotnet run --project Group04/Boundaries/Boundaries.csproj --configuration Release
dotnet run --project Group04/Collections/Collections.csproj --configuration Release
dotnet run --project Group04/Resources/Resources.csproj --configuration Release
dotnet run --project Group04/Search/Search.csproj --configuration Release
```


The table above maps the numbered listings to their source and behavior checks. Run the locked restore, full build and TUnit commands at the start of this README to reproduce the automated verification.
