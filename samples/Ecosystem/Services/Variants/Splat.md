# Splat package lessons

Source snapshot: [v21.0.0](https://github.com/reactiveui/splat/releases/tag/v21.0.0), commit `8cfe76a7b7023f4c1be72113a20cff2b7d77ee96`. Every snippet below is an independent lesson; use a separate application project for each container or backend. The package producers and target frameworks can be inspected in the [release source projects](https://github.com/reactiveui/splat/tree/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src). SDK evaluation reports Version=1.0.0 before the MinVer build target runs; the release version is 21.0.0.

For production lessons create a console project targeting net10.0, then run `dotnet add package PACKAGE --version 21.0.0`, substituting the section package. Drawing needs the platform TFM described there. Snippets show top-level programs unless they declare a function taking a host-configured backend. They were reviewed against source and are not claimed as compiled integration tests. The upstream source uses preview language mode; extension-member call sites need a compatible modern compiler.


## Splat

### Application defaults and geometry

Initialize application services once at startup. The geometry operation returns (6, 8); it does not mutate the original point. The umbrella package references Builder and Logging while preserving forwarded core types.

```csharp
using Splat;
using System.Drawing;
var resolver = new InstanceGenericFirstDependencyResolver();
resolver.InitializeSplat();
var scaled = new PointF(3, 4).ScaledBy(2);
Console.WriteLine($"{scaled.X}, {scaled.Y}");
```

Evidence: [Splat/ServiceLocation/ServiceLocationInitializationExtensions.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat/ServiceLocation/ServiceLocationInitializationExtensions.cs), [Splat/Splat.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat/Splat.csproj).


## Splat.ApplicationInsights

### Track an import feature session

Supply a TelemetryClient initialized by the host for the corresponding Application Insights SDK generation. Construction records feature start; SubFeature links a child to its parent; OnException reports the supplied failure; disposal records feature end. Use separate SDK-generation projects for the two adapters because their namespaces and dependency versions differ. This example reports a synthetic failure without throwing it.

```csharp
using Splat.ApplicationInsights;
void TrackImport(Microsoft.ApplicationInsights.TelemetryClient telemetryClient)
{
    using var session = new ApplicationInsightsFeatureUsageTrackingSession("Import", telemetryClient);
    using var child = session.SubFeature("Decode");
    child.OnException(new InvalidOperationException("Malformed document"));
    Console.WriteLine(session.FeatureReference);
}
```

Evidence: [Splat.ApplicationInsights/ApplicationInsightsFeatureUsageTrackingSession.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.ApplicationInsights/ApplicationInsightsFeatureUsageTrackingSession.cs), [Splat.ApplicationInsights/Splat.ApplicationInsights.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.ApplicationInsights/Splat.ApplicationInsights.csproj).


## Splat.ApplicationInsightsV3

### Track an import feature session

Supply a TelemetryClient initialized by the host for the corresponding Application Insights SDK generation. Construction records feature start; SubFeature links a child to its parent; OnException reports the supplied failure; disposal records feature end. Use separate SDK-generation projects for the two adapters because their namespaces and dependency versions differ. This example reports a synthetic failure without throwing it.

```csharp
using Splat.ApplicationInsightsV3;
void TrackImport(Microsoft.ApplicationInsights.TelemetryClient telemetryClient)
{
    using var session = new ApplicationInsightsFeatureUsageTrackingSession("Import", telemetryClient);
    using var child = session.SubFeature("Decode");
    child.OnException(new InvalidOperationException("Malformed document"));
    Console.WriteLine(session.FeatureReference);
}
```

Evidence: [Splat.ApplicationInsightsV3/ApplicationInsightsFeatureUsageTrackingSession.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.ApplicationInsightsV3/ApplicationInsightsFeatureUsageTrackingSession.cs), [Splat.ApplicationInsightsV3/Splat.ApplicationInsightsV3.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.ApplicationInsightsV3/Splat.ApplicationInsightsV3.csproj).


## Splat.Autofac

### Build and attach the Autofac scope

Register through the adapter while the builder is mutable, then set the built lifetime scope before resolving. This explicitly owned adapter avoids changing AppLocator. Dispose the container after consumers finish.

```csharp
using Splat;
using Splat.Autofac;
using Autofac;
var builder = new ContainerBuilder();
using var resolver = new AutofacDependencyResolver(builder);
resolver.RegisterConstant<string>("autofac");
using var container = builder.Build();
resolver.SetLifetimeScope(container);
Console.WriteLine(resolver.GetService<string>());
```

Evidence: [Splat.Autofac/AutofacDependencyResolver.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Autofac/AutofacDependencyResolver.cs), [Splat.Autofac/Splat.Autofac.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Autofac/Splat.Autofac.csproj).


## Splat.Builder

### Compose startup registration

Build applies the queued registration and exposes the resulting application resolver. Configure all modules before Build. Builder state includes process-wide guards, so this is a single startup composition example.

```csharp
using Splat;
using Splat.Builder;
using var resolver = new InstanceGenericFirstDependencyResolver();
var app = new AppBuilder(resolver, resolver)
    .WithCustomRegistration(r => r.RegisterConstant<string>("ready"))
    .Build();
Console.WriteLine(app.Current?.GetService<string>());
```

Evidence: [Splat.Builder/AppBuilder.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Builder/AppBuilder.cs), [Splat.Builder/Splat.Builder.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Builder/Splat.Builder.csproj).


## Splat.Core

### An isolated service registry

The named registration returns production. The unnamed factory creates a fresh identifier on every resolution. Keep the resolver as an explicit dependency when independent application instances require isolated registrations.

```csharp
using Splat;
using var resolver = new InstanceGenericFirstDependencyResolver();
resolver.RegisterConstant<string>("production", "environment");
resolver.Register<string>(() => Guid.NewGuid().ToString());
Console.WriteLine(resolver.GetService<string>("environment"));
Console.WriteLine(resolver.GetService<string>());
```

Evidence: [Splat.Core/ServiceLocation/InstanceGenericFirst/InstanceGenericFirstDependencyResolver.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Core/ServiceLocation/InstanceGenericFirst/InstanceGenericFirstDependencyResolver.cs), [Splat.Core/Splat.Core.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Core/Splat.Core.csproj).


## Splat.Drawing

### Load and save with the platform imaging stack

Select a platform TFM, such as net10.0-windows10.0.19041.0 with WPF enabled, or an Android/Apple TFM with its workload installed. Registration chooses the compiled platform loader. On plain .NET TFMs it does not provide a native imaging backend; use the SkiaSharp lesson. Keep streams alive until asynchronous operations finish and dispose the bitmap.

```csharp
using Splat;
using var resolver = new InstanceGenericFirstDependencyResolver();
resolver.RegisterPlatformBitmapLoader();
var loader = resolver.GetService<IBitmapLoader>()
    ?? throw new InvalidOperationException("No platform bitmap loader");
using var source = File.OpenRead("photo.png");
using var bitmap = await loader.Load(source, 128, 128)
    ?? throw new InvalidOperationException("Image decoding failed");
using var target = File.Create("thumbnail.png");
await bitmap.Save(CompressedBitmapFormat.Png, 1.0f, target);
```

Evidence: [Splat.Drawing/Bitmaps/IBitmapLoader.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Drawing/Bitmaps/IBitmapLoader.cs), [Splat.Drawing/Splat.Drawing.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Drawing/Splat.Drawing.csproj).


## Splat.DryIoc

### Resolve through a DryIoc adapter

The adapter translates Splat registrations into DryIoc registrations. Resolve through this same adapter and keep the container alive while services are in use. The startup extension UseDryIocDependencyResolver instead installs an application-wide locator.

```csharp
using Splat;
using Splat.DryIoc;
using var container = new DryIoc.Container();
using var resolver = new DryIocDependencyResolver(container);
resolver.RegisterConstant<string>("dryioc");
Console.WriteLine(resolver.GetService<string>());
```

Evidence: [Splat.DryIoc/DryIocDependencyResolver.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.DryIoc/DryIocDependencyResolver.cs), [Splat.DryIoc/Splat.DryIoc.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.DryIoc/Splat.DryIoc.csproj).


## Splat.Exceptionless

### Route Splat logging to Exceptionless

Call ReportImport after configuring the backend. The extension registers an ILogManager that creates type-specific full loggers. The final Info call reaches the selected backend and is visible only when its filtering rules and destination permit it. Keep the backend alive through all logging, flush asynchronous providers at shutdown, and avoid configuring the reverse AddSplat Microsoft logging provider in a cycle with this bridge. This local demonstration uses the upstream cancellation plugin pattern from MutableDependencyResolverExtensionsCoverageTests, so the example exercises logging without delivering a synthetic event to a server. Replace cancellation with actual host configuration when delivery is intended.

```csharp
using Splat;
using Splat.Exceptionless;
// Supply the host-owned ExceptionlessClient configured with its endpoint and key.
void ReportImport(Exceptionless.ExceptionlessClient exceptionlessClient)
{
    using var resolver = new InstanceGenericFirstDependencyResolver();
    resolver.UseExceptionlessWithWrappingFullLogger(exceptionlessClient);
    var logger = resolver.GetService<ILogManager>()
        ?? throw new InvalidOperationException("Log manager missing");
    logger.GetLogger(typeof(string)).Info("Import completed");
}

var client = new Exceptionless.ExceptionlessClient();
client.Configuration.ApiKey = "example-key";
client.Configuration.AddPlugin("cancel", context => context.Cancel = true);
ReportImport(client);
```

Evidence: [Splat.Exceptionless/MutableDependencyResolverExtensions.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Exceptionless/MutableDependencyResolverExtensions.cs), [Splat.Exceptionless/Splat.Exceptionless.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Exceptionless/Splat.Exceptionless.csproj).


## Splat.Log4Net

### Route Splat logging to Log4Net

Call ReportImport after configuring the backend. The extension registers an ILogManager that creates type-specific full loggers. The final Info call reaches the selected backend and is visible only when its filtering rules and destination permit it. Keep the backend alive through all logging, flush asynchronous providers at shutdown, and avoid configuring the reverse AddSplat Microsoft logging provider in a cycle with this bridge.

```csharp
using Splat;
using Splat.Log4Net;
// Configure log4net appenders before installing the adapter.
void ReportImport()
{
    using var resolver = new InstanceGenericFirstDependencyResolver();
    resolver.UseLog4NetWithWrappingFullLogger();
    var logger = resolver.GetService<ILogManager>()
        ?? throw new InvalidOperationException("Log manager missing");
    logger.GetLogger(typeof(string)).Info("Import completed");
}
```

Evidence: [Splat.Log4Net/MutableDependencyResolverExtensions.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Log4Net/MutableDependencyResolverExtensions.cs), [Splat.Log4Net/Splat.Log4Net.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Log4Net/Splat.Log4Net.csproj).


## Splat.Logging

### Capture a type-specific message

The resolver supplies the low-level logger; DefaultLogManager wraps it with the requested type prefix. Info passes the configured minimum level. A StringWriter makes the outcome observable without a process-wide LogHost.

```csharp
using Splat;
using var resolver = new InstanceGenericFirstDependencyResolver();
using var output = new StringWriter();
resolver.RegisterConstant<Splat.ILogger>(new ConsoleLogger(output) { Level = LogLevel.Info });
var logger = new DefaultLogManager(resolver).GetLogger(typeof(string));
logger.Info("Import completed");
Console.WriteLine(output.ToString());
```

Evidence: [Splat.Logging/DefaultLogManager.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Logging/DefaultLogManager.cs), [Splat.Logging/Splat.Logging.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Logging/Splat.Logging.csproj).


## Splat.Microsoft.Extensions.DependencyInjection

### Adapt a service collection

The provider-based constructor uses an already built provider. Finish service registrations before building it. For application startup the service-collection extension and later provider extension form a two-stage handoff, updating the existing adapter with the built provider.

```csharp
using Splat;
using Microsoft.Extensions.DependencyInjection;
using Splat.Microsoft.Extensions.DependencyInjection;
var services = new ServiceCollection();
services.AddSingleton<string>("microsoft-di");
using var provider = services.BuildServiceProvider();
using var resolver = new MicrosoftDependencyResolver(provider);
Console.WriteLine(resolver.GetService<string>());
```

Evidence: [Splat.Microsoft.Extensions.DependencyInjection/MicrosoftDependencyResolver.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Microsoft.Extensions.DependencyInjection/MicrosoftDependencyResolver.cs), [Splat.Microsoft.Extensions.DependencyInjection/Splat.Microsoft.Extensions.DependencyInjection.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Microsoft.Extensions.DependencyInjection/Splat.Microsoft.Extensions.DependencyInjection.csproj).


## Splat.Microsoft.Extensions.Logging

### Route Splat logging to Microsoft.Extensions.Logging

Call ReportImport after configuring the backend. The extension registers an ILogManager that creates type-specific full loggers. The final Info call reaches the selected backend and is visible only when its filtering rules and destination permit it. Keep the backend alive through all logging, flush asynchronous providers at shutdown, and avoid configuring the reverse AddSplat Microsoft logging provider in a cycle with this bridge.

```csharp
using Splat;
using Splat.Microsoft.Extensions.Logging;
// Supply the host-owned ILoggerFactory configured with providers.
void ReportImport(Microsoft.Extensions.Logging.ILoggerFactory loggerFactory)
{
    using var resolver = new InstanceGenericFirstDependencyResolver();
    resolver.UseMicrosoftExtensionsLoggingWithWrappingFullLogger(loggerFactory);
    var logger = resolver.GetService<ILogManager>()
        ?? throw new InvalidOperationException("Log manager missing");
    logger.GetLogger(typeof(string)).Info("Import completed");
}
```

Evidence: [Splat.Microsoft.Extensions.Logging/MicrosoftExtensionsLoggingExtensions.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Microsoft.Extensions.Logging/MicrosoftExtensionsLoggingExtensions.cs), [Splat.Microsoft.Extensions.Logging/Splat.Microsoft.Extensions.Logging.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Microsoft.Extensions.Logging/Splat.Microsoft.Extensions.Logging.csproj).


## Splat.Ninject

### Resolve through an owned kernel

The kernel owns the underlying bindings. Constant registration and resolution exercise the bridge in both directions. Install UseNinjectDependencyResolver only in application startup when shared locator access is intended.

```csharp
using Splat;
using Splat.Ninject;
using var kernel = new Ninject.StandardKernel();
using var resolver = new NinjectDependencyResolver(kernel);
resolver.RegisterConstant<string>("ninject");
Console.WriteLine(resolver.GetService<string>());
```

Evidence: [Splat.Ninject/NinjectDependencyResolver.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Ninject/NinjectDependencyResolver.cs), [Splat.Ninject/Splat.Ninject.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Ninject/Splat.Ninject.csproj).


## Splat.NLog

### Route Splat logging to NLog

Call ReportImport after configuring the backend. The extension registers an ILogManager that creates type-specific full loggers. The final Info call reaches the selected backend and is visible only when its filtering rules and destination permit it. Keep the backend alive through all logging, flush asynchronous providers at shutdown, and avoid configuring the reverse AddSplat Microsoft logging provider in a cycle with this bridge. This local memory target gives a concrete destination and prints Import completed; the registration/rule pattern is also exercised in upstream NLogLoggerTests.

```csharp
using Splat;
using Splat.NLog;
// Configure NLog targets and rules before installing the adapter.
void ReportImport()
{
    using var resolver = new InstanceGenericFirstDependencyResolver();
    resolver.UseNLogWithWrappingFullLogger();
    var logger = resolver.GetService<ILogManager>()
        ?? throw new InvalidOperationException("Log manager missing");
    logger.GetLogger(typeof(string)).Info("Import completed");
}

var config = new NLog.Config.LoggingConfiguration();
var target = new NLog.Targets.MemoryTarget("capture") { Layout = "${message}" };
config.AddTarget(target);
config.LoggingRules.Add(new NLog.Config.LoggingRule("*", NLog.LogLevel.Info, target));
NLog.LogManager.Configuration = config;
ReportImport();
foreach (var message in target.Logs) Console.WriteLine(message);
```

Evidence: [Splat.NLog/MutableDependencyResolverExtensions.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.NLog/MutableDependencyResolverExtensions.cs), [Splat.NLog/Splat.NLog.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.NLog/Splat.NLog.csproj).


## Splat.Prism

### Use the Prism container contract

Construction installs its resolver in AppLocator; disposal restores a fresh default resolver. Instance registration and Resolve use Prism abstractions backed by Splat. Scoped containers and several advanced registration forms throw NotSupportedException, so do not use this bridge for scoped web-service lifetimes.

```csharp
using Splat.Prism;
using var container = new SplatContainerExtension();
container.RegisterInstance(typeof(string), "prism");
Console.WriteLine(container.Resolve(typeof(string)));
```

Evidence: [Splat.Prism/SplatContainerExtension.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Prism/SplatContainerExtension.cs), [Splat.Prism/Splat.Prism.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Prism/Splat.Prism.csproj).


## Splat.Raygun

### Track a feature with Raygun

Supply a RaygunClient and matching settings configured by application startup. The adapter sends feature metadata in custom messages through background sends. Child sessions retain their parent reference, and OnException reports the failure. Delivery is asynchronous: printing the identifier proves session creation, not receipt by the remote service.

```csharp
using Splat;
using Mindscape.Raygun4Net;
void TrackImport(RaygunClient client, RaygunSettings settings)
{
    using var session = new RaygunFeatureUsageTrackingSession("Import", client, settings);
    using var child = session.SubFeature("Decode");
    child.OnException(new InvalidOperationException("Malformed document"));
    Console.WriteLine(session.FeatureReference);
}
```

Evidence: [Splat.Raygun/RaygunFeatureUsageTrackingSession.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Raygun/RaygunFeatureUsageTrackingSession.cs), [Splat.Raygun/Splat.Raygun.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Raygun/Splat.Raygun.csproj).


## Splat.Serilog

### Route Splat logging to Serilog

Call ReportImport after configuring the backend. The extension registers an ILogManager that creates type-specific full loggers. The final Info call reaches the selected backend and is visible only when its filtering rules and destination permit it. Keep the backend alive through all logging, flush asynchronous providers at shutdown, and avoid configuring the reverse AddSplat Microsoft logging provider in a cycle with this bridge.

```csharp
using Splat;
using Splat.Serilog;
// Supply a host-owned Serilog logger configured with the desired sinks.
void ReportImport(Serilog.ILogger serilogLogger)
{
    using var resolver = new InstanceGenericFirstDependencyResolver();
    resolver.UseSerilogFullLogger(serilogLogger);
    var logger = resolver.GetService<ILogManager>()
        ?? throw new InvalidOperationException("Log manager missing");
    logger.GetLogger(typeof(string)).Info("Import completed");
}
```

Evidence: [Splat.Serilog/MutableDependencyResolverExtensions.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Serilog/MutableDependencyResolverExtensions.cs), [Splat.Serilog/Splat.Serilog.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.Serilog/Splat.Serilog.csproj).


## Splat.SimpleInjector

### Separate initialization from resolution

Collect factories in SimpleInjectorInitializer before adapting the container. The resolver imports those factories. Simple Injector locks registration once services are resolved; finish startup registration first. Splat contracts are retained separately because this container has no native keyed registrations.

```csharp
using Splat;
using Splat.SimpleInjector;
using var container = new SimpleInjector.Container();
using var initializer = new SimpleInjectorInitializer();
initializer.RegisterConstant<string>("simple-injector");
using var resolver = new SimpleInjectorDependencyResolver(container, initializer);
Console.WriteLine(resolver.GetService<string>());
```

Evidence: [Splat.SimpleInjector/SimpleInjectorDependencyResolver.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.SimpleInjector/SimpleInjectorDependencyResolver.cs), [Splat.SimpleInjector/Splat.SimpleInjector.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.SimpleInjector/Splat.SimpleInjector.csproj).


## Splat.SkiaSharp

### Produce a thumbnail on plain .NET

Install the Skia native assets appropriate to the host alongside this adapter. The explicit extension registers a lazy SkiaBitmapLoader; it does not scan assemblies. Load resizes the image, and Save writes PNG data. The native bitmap is disposable.

```csharp
using Splat;
using Splat.SkiaSharp;
using var resolver = new InstanceGenericFirstDependencyResolver();
resolver.UseSkiaSharpBitmapLoader();
var loader = resolver.GetService<IBitmapLoader>()
    ?? throw new InvalidOperationException("Loader registration failed");
using var input = File.OpenRead("photo.png");
using var bitmap = await loader.Load(input, 128, 128)
    ?? throw new InvalidOperationException("Image decoding failed");
using var output = File.Create("thumbnail.png");
await bitmap.Save(CompressedBitmapFormat.Png, 1.0f, output);
```

Evidence: [Splat.SkiaSharp/MutableDependencyResolverExtensions.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.SkiaSharp/MutableDependencyResolverExtensions.cs), [Splat.SkiaSharp/Splat.SkiaSharp.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/Splat.SkiaSharp/Splat.SkiaSharp.csproj).


## Splat.Common.Test

### Capture logger calls with upstream test support

This project evaluates IsPackable=true even though it lives under tests and has no explicit PackageId. It is upstream support code, published on NuGet as 21.0.0, confirmed by the saved splat-common-test-nuget.json index. It is test support rather than an application backend. Install Splat.Common.Test 21.0.0 to use the public mock APIs. TextLogger exposes captured entries; the snippet prints Info: completed. AppLocatorScope and BitmapLoaderScope also restore static state, but do not make concurrent global-state tests safe.

```csharp
using Splat;
using Splat.Tests.Mocks;
var logger = new TextLogger();
logger.Write("completed", LogLevel.Info);
foreach (var entry in logger.Logs)
    Console.WriteLine($"{entry.logLevel}: {entry.message}");
```

Evidence: [tests/Splat.Common.Test/TextLogger.cs](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/tests/Splat.Common.Test/TextLogger.cs), [tests/Splat.Common.Test/Splat.Common.Test.csproj](https://github.com/reactiveui/splat/blob/8cfe76a7b7023f4c1be72113a20cff2b7d77ee96/src/tests/Splat.Common.Test/Splat.Common.Test.csproj).
