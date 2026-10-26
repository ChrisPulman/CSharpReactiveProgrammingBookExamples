# Refit packages: a typed request, five extensions

This lesson uses the stable [v16.3.0 release](https://github.com/reactiveui/refit/releases/tag/v16.3.0), revision `053873c309b518d21aa128c246ff8c8b2e38bed4`. All six shipping projects target `net462;net470;net471;net472;net48;net481;net8.0;net9.0;net10.0;net11.0`. Use a `net10.0` console project with nullable and implicit usings enabled. The snippets below are independent exercises; each states its package setup and expected result.

The generator `InterfaceStubGenerator.Roslyn48`, `Refit.Analyzers.Roslyn48` and `Refit.CodeFixes.Roslyn48` have `IsPackable=false`. Their assemblies are bundled under `analyzers/dotnet/roslyn4.8/cs` in **Refit**. There is no separate source-generation or System.Text.Json NuGet package in this release. System.Text.Json is core functionality.

## Refit — build the contract

Install `dotnet add package Refit --version 16.3.0`. Add these public declarations in `Contract.cs`:

```csharp
using Refit;
public sealed record Product(int Id, string Name);
public interface IProducts
{
    [Get("/products/{id}")]
    Task<Product> GetAsync(int id, CancellationToken cancellationToken);
}
```

In `Program.cs`, provide a transport whose response is deterministic:

```csharp
using System.Net;
using Refit;

using var client = new HttpClient(new ProductHandler())
    { BaseAddress = new Uri("https://example.test") };
var api = RestService.ForGenerated<IProducts>(client);
var product = await api.GetAsync(7, CancellationToken.None);
Console.WriteLine(product.Name); // Bearing

sealed class ProductHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request.Method != HttpMethod.Get || request.RequestUri?.AbsolutePath != "/products/7")
            throw new InvalidOperationException("Unexpected request.");
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"id\":7,\"name\":\"Bearing\"}",
                System.Text.Encoding.UTF8, "application/json")
        });
    }
}
```

`ForGenerated` selects the generated inline client explicitly. Cancellation remains attached to the request; do not hide it in a fire-and-forget subscription. The caller owns `HttpClient` and its handler. For Native AOT, supply a `JsonSerializerContext` using the `ForGenerated<T>(HttpClient, JsonSerializerContext)` overload instead of reflection JSON serialization.

Source: `src/Refit/Refit.csproj`, `src/Refit/RestService.cs`, and `src/Refit/PublicAPI/net10.0/PublicAPI.txt` in the pinned checkout.

## Refit.HttpClientFactory — compose the transport lifetime

Install `Refit.HttpClientFactory` **16.3.0** alongside Refit **16.3.0**. Reuse `Contract.cs` and `ProductHandler` from the first exercise. Replace the top-level program with:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Refit;

var services = new ServiceCollection();
services.AddRefitGeneratedClient<IProducts>()
    .ConfigureHttpClient(client => client.BaseAddress = new Uri("https://example.test"))
    .ConfigurePrimaryHttpMessageHandler(() => new ProductHandler());
await using var provider = services.BuildServiceProvider();
var product = await provider.GetRequiredService<IProducts>()
    .GetAsync(7, CancellationToken.None);
Console.WriteLine(product.Name); // Bearing
```

The returned `IHttpClientBuilder` is the composition point for handlers and HTTP policy. Each handler factory invocation supplies a handler owned by the factory; do not dispose that handler in the view model. `AddRefitGeneratedClient` is the explicit generated alternative to the reflection-compatible `AddRefitClient` registration.

Source: `src/Refit.HttpClientFactory/Refit.HttpClientFactory.csproj` and its `PublicAPI/net10.0/PublicAPI.txt`.

## Refit.Newtonsoft.Json — preserve a legacy wire name

Install Refit **16.3.0** and `Refit.Newtonsoft.Json` **16.3.0**. This standalone exercise deliberately uses Json.NET's wire-name attribute:

```csharp
using Newtonsoft.Json;
using Refit;

var serializer = new NewtonsoftJsonContentSerializer(new JsonSerializerSettings
    { NullValueHandling = NullValueHandling.Ignore, TypeNameHandling = TypeNameHandling.None });
using var body = serializer.ToHttpContent(new LegacyProduct { Name = "Bearing" });
Console.WriteLine(await body.ReadAsStringAsync()); // {"display_name":"Bearing"}
var copy = await serializer.FromHttpContentAsync<LegacyProduct>(body, CancellationToken.None);
Console.WriteLine(copy?.Name); // Bearing
var settings = new RefitSettings(serializer);

public sealed class LegacyProduct
{
    [JsonProperty("display_name")]
    public string? Name { get; set; }
}
```

To connect it to the first contract, pass `settings` to `RestService.ForGenerated<IProducts>(client, settings)`. The contract and cancellation do not change; serialization is composed through `RefitSettings.ContentSerializer`.

Source: `src/Refit.Newtonsoft.Json/NewtonsoftJsonContentSerializer.cs` and `src/examples/Documentation/Serialization/Other/OtherSerializers.cs`.

## Refit.Xml — round-trip an XML service payload

Install Refit **16.3.0** and `Refit.Xml` **16.3.0**:

```csharp
using System.Xml.Serialization;
using Refit;

var serializer = new XmlContentSerializer();
using var body = serializer.ToHttpContent(new XmlProduct { Id = 7, Name = "Bearing" });
Console.WriteLine(body.Headers.ContentType?.MediaType); // application/xml
var copy = await serializer.FromHttpContentAsync<XmlProduct>(body, CancellationToken.None);
Console.WriteLine(copy?.Name); // Bearing
var settings = new RefitSettings(serializer);

[XmlRoot("product")]
public sealed class XmlProduct
{
    public int Id { get; set; }
    [XmlElement("display_name")]
    public string Name { get; set; } = string.Empty;
}
```

To issue a request, declare `[Get("/products/{id}")] Task<XmlProduct> GetAsync(int id, CancellationToken cancellationToken);` and create that generated client with these `settings`. Configure `XmlContentSerializerSettings` when the service requires namespaces or reader/writer settings. Keep XML DTOs public with a parameterless constructor for `XmlSerializer`.

Source: `src/Refit.Xml/XmlContentSerializer.cs`, `XmlContentSerializerSettings.cs`, and `src/examples/Documentation/Serialization/Other/OtherSerializers.cs`.

## Refit.Reflection — explicitly build a runtime request delegate

Install Refit **16.3.0** and `Refit.Reflection` **16.3.0**. This exercise builds the delegate at runtime rather than relying on the inline path:

```csharp
using Refit;

using var client = new HttpClient { BaseAddress = new Uri("https://example.test") };
var builder = RequestBuilder.ForType<ILookup>();
var invoke = builder.BuildRestResultFuncForMethod(nameof(ILookup.BuildAsync), new[] { typeof(int) });
using var request = await (Task<HttpRequestMessage>)invoke(client, new object[] { 7 })!;
Console.WriteLine(request.RequestUri); // /products/7

public interface ILookup
{
    [Get("/products/{id}")]
    Task<HttpRequestMessage> BuildAsync(int id);
}
```

Here `Task<HttpRequestMessage>` constructs the request without sending it, so the exercise needs no server. Supplying parameter types selects the correct overload. The package contains the opt-in reflection implementation discovered by core Refit; its public entry points remain `RequestBuilder` and `RestService` in Refit. The reflection path carries trimming/dynamic-code requirements. Use it deliberately for unsupported inline interface shapes, and assess those requirements when publishing.

Source: `src/Refit.Reflection/Refit.Reflection.csproj`, `src/Refit/RequestBuilder.cs`, and `src/examples/Documentation/Clients/Reflection/ReflectionClients.cs`.

## Refit.Testing — verify the HTTP boundary

Install Refit **16.3.0** and `Refit.Testing` **16.3.0**. Reuse the `IProducts` contract. The standalone program below verifies the route without a live network:

```csharp
using Refit.Testing;

using var http = new StubHttp();
http.Add(Route.Get("/products/7"), Reply.Json("{\"id\":7,\"name\":\"Bearing\"}"));
var api = http.CreateGeneratedClient<IProducts>("https://example.test");
var product = await api.GetAsync(7, CancellationToken.None);
Console.WriteLine(product.Name); // Bearing
Console.WriteLine(http.Requests.Count); // 1
await http.VerifyAllCalledAsync();
```

The route registration is consumed by the request and `VerifyAllCalledAsync` detects an unused expectation. An unexpected request fails at the handler boundary. In the book's TUnit suite, check `product.Name` and `http.Requests.Count` using only TUnit assertions, then await route verification. `Reply.From` accepts a cancellation-aware async response function when a test needs to control completion. `StubHttp` also supports bounded request-body capture and explicit network behavior; use those only when they are relevant to the behavior under test.

Source: `src/Refit.Testing/StubHttp.cs`, `Route.cs`, `Reply.cs`, and `PublicAPI/net10.0/PublicAPI.txt`.

## Combined service pipeline

Use the generated Refit client as the HTTP adapter in the [Services pipeline](../README.md): compose request scheduling around the typed call, cache the returned DTO after success, and publish observable UI state from the result. Keep HTTP serialization inside Refit settings and disposal inside the service lifetime. HttpClientFactory replaces manual transport construction; Newtonsoft or XML replaces the content serializer; Reflection is an explicit alternative request-building path; Testing replaces the network boundary during deterministic verification.

The six exercises are checked against pinned source APIs. They are teaching snippets, not a claim that every serializer/reflection/AOT configuration was built or executed in this repository.
