using ReactiveUI.Primitives.Async;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FactoryScope.Blazor.Tests;

public sealed class BlazorPageTests
{
    /// <summary>The search page renders state changes dispatched by the async service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Search_Should_Render_Service_State()
    {
        await using var service = new SearchStateService();
        await using var provider = new ServiceCollection().AddLogging().AddSingleton(service).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());
        var page = await renderer.Dispatcher.InvokeAsync(() => renderer.RenderComponentAsync<Search>());
        var loading = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var subscription = await service.States.SubscribeAsync(async (state, token) =>
        {
            if (state.IsLoading)
            {
                loading.TrySetResult();
                await release.Task.WaitAsync(token);
            }
        });
        var search = service.SearchAsync("rendered").AsTask();
        try
        {
            await loading.Task.WaitAsync(TimeSpan.FromSeconds(5));
            var loadingHtml = await renderer.Dispatcher.InvokeAsync(page.ToHtmlString);
            await Assert.That(loadingHtml).Contains("Loading...");
            await Assert.That(loadingHtml).Contains("Searching...");
        }
        finally
        {
            release.TrySetResult();
            await search;
        }

        var html = await renderer.Dispatcher.InvokeAsync(page.ToHtmlString);

        await Assert.That(html).Contains("Status: Complete");
        await Assert.That(html).Contains("rendered result 1");
        await Assert.That(html).Contains("rendered result 3");
        await Assert.That(html).DoesNotContain("Loading...");
    }

    /// <summary>The event page keeps the newest twenty events in reverse arrival order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventsPage_Should_Bound_And_Order_Events()
    {
        await using var service = new DeviceEventStreamService();
        await using var provider = new ServiceCollection().AddLogging().AddSingleton(service).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());
        var page = await renderer.Dispatcher.InvokeAsync(() => renderer.RenderComponentAsync<EventsPage>());

        for (var i = 0; i < 25; i++)
        {
            await service.PublishEventAsync(new DeviceEvent($"dev-{i}", $"Event {i}", "Info", DateTimeOffset.UtcNow));
        }

        var html = await renderer.Dispatcher.InvokeAsync(page.ToHtmlString);
        await Assert.That(html.Split("<li>", StringSplitOptions.None).Length - 1).IsEqualTo(20);
        await Assert.That(html).DoesNotContain("dev-4 -");
        await Assert.That(html).Contains("dev-5 -");
        await Assert.That(html.IndexOf("dev-24 -", StringComparison.Ordinal))
            .IsLessThan(html.IndexOf("dev-23 -", StringComparison.Ordinal));
    }

    /// <summary>Disposing the renderer removes the page subscription while the service remains usable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventsPage_Disposal_Should_Detach_From_Service()
    {
        await using var service = new DeviceEventStreamService();
        await using var provider = new ServiceCollection().AddLogging().AddSingleton(service).BuildServiceProvider();
        var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());
        await renderer.Dispatcher.InvokeAsync(() => renderer.RenderComponentAsync<EventsPage>());
        await renderer.DisposeAsync();
        var events = new List<DeviceEvent>();
        await using var subscription = await service.Events.SubscribeAsync(events.Add);
        var evt = new DeviceEvent("still-active", "After page disposal", "Info", DateTimeOffset.UtcNow);

        await service.PublishEventAsync(evt);

        await Assert.That(events).IsEquivalentTo(new[] { evt });
    }
}

