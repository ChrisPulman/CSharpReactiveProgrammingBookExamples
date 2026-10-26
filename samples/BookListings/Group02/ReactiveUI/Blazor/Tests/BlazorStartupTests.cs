using BookListings.BlazorExamples;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;
using TUnit.Core;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
namespace BookListings.BlazorExamples.Tests;
[NotInParallel]
public sealed class BlazorStartupTests
{
    [Test]
    public async Task Results_AsyncStream_UpdatesOnRendererAndUnsubscribesOnDispose()
    {
        await using var app = BlazorStartup.Build([]);
        await using var model = new SearchViewModel();
        var services = new ServiceCollection().AddLogging().AddSingleton<ISearchService, SearchService>()
            .AddSingleton(model).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var root = await renderer.Dispatcher.InvokeAsync(() => renderer.RenderComponentAsync<Search>());
        await model.PublishResultsAsync([new("Pump pressure")], CancellationToken.None);
        await renderer.Dispatcher.InvokeAsync(async () =>
        {
            await Assert.That(root.ToHtmlString()).Contains("Pump pressure");
            await Assert.That(model.Results[0].Title).IsEqualTo("Pump pressure");
        });
        await renderer.DisposeAsync();
        await model.PublishResultsAsync([new("After disposal")], CancellationToken.None);
        await Assert.That(model.Results[0].Title).IsEqualTo("Pump pressure");
        await services.DisposeAsync();
    }
    [Test]
    public async Task Startup_SearchRoute_RendersReactiveComponent()
    {
        await using var app = BlazorStartup.Build([]);
        app.Urls.Add("http://127.0.0.1:0");
        await app.StartAsync();
        try
        {
            var addresses = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!;
            using var client = new HttpClient { BaseAddress = new Uri(addresses.Addresses.Single()) };
            var html = await client.GetStringAsync("/search");
            await Assert.That(html).Contains("<input");
            await Assert.That(html).Contains("Search</button>");
            await using var scope = app.Services.CreateAsyncScope();
            var vm = scope.ServiceProvider.GetRequiredService<SearchViewModel>();
            vm.Query = " pump ";
            vm.Results = await scope.ServiceProvider.GetRequiredService<ISearchService>().SearchAsync(vm.Query, CancellationToken.None);
            await Assert.That(vm.Results[0].Title).IsEqualTo("pump");
        }
        finally { await app.StopAsync(); }
    }
}

