

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reactive.Linq;
using System.Windows.Threading;
using TUnit.Assertions;
using TUnit.Core;

namespace BookListings.Group03.Platforms;

[NotInParallel]
public sealed class PlatformTests
{
    [Test]
    public async Task Listing57_Wpf_startup_configures_builder()
    {
        var configured = await OnSta(() =>
        {
            var app = new App();
            app.Startup += (_, _) => app.Dispatcher.BeginInvoke(() => app.Shutdown());
            app.Run();
            return app.StartupConfigured;
        });
        await Assert.That(configured).IsTrue();
    }

    [Test]
    public async Task Listing58_Blazor_renders_reactive_alarm_state()
    {
        using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var vm = new AlarmPanelViewModel { AlarmCount = 2 };
        await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync<AlarmPanel>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(AlarmPanel.ViewModel)] = vm }));
            await Assert.That(output.ToHtmlString()).IsEqualTo("<output>2</output>");
            vm.AlarmCount = 5;
            await Assert.That(output.ToHtmlString()).IsEqualTo("<output>5</output>");
        });
    }

    private static Task<T> OnSta<T>(Func<T> action)
    {
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try { completion.SetResult(action()); }
            catch (Exception error) { completion.SetException(error); }
            finally { System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completion.Task;
    }
}


