using BookListings.ReactiveExamples;
using ReactiveUI;
using Splat;
using TUnit.Core;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
namespace BookListings.WpfExamples.Tests;
public sealed class AppTests
{
    [Test]
    public async Task Startup_RegistersScreenSingleton()
    {
        var completion = new TaskCompletionSource<IScreen?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                _ = System.Windows.Threading.Dispatcher.CurrentDispatcher;
                App.ConfigureReactiveUI();
                completion.SetResult(Locator.Current.GetService<IScreen>());
            }
            catch (Exception error) { completion.SetException(error); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        var first = await completion.Task;
        await Assert.That(first).IsTypeOf<AppBootstrapper>();
        await Assert.That(ReferenceEquals(first, Locator.Current.GetService<IScreen>())).IsTrue();
    }
}
