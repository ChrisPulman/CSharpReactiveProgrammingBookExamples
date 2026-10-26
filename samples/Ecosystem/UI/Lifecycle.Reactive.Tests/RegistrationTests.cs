using ReactiveUI.Reactive.Builder;
using ReactiveUI.Testing;
using System.Reactive.Concurrency;
using System.Windows.Input;
using System.Reactive.Linq;
using TUnit.Assertions;
using TUnit.Core;
namespace Book.UI.Tests;
public sealed class ReactiveRegistrationTests
{
    /// <summary>The Rx form keeps the same contract with a different command identity.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reactive_Validation_GatesCommand() => await RxTest.AppBuilderTestAsync(async () =>
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithMainThreadScheduler(ImmediateScheduler.Instance).WithCoreServices().BuildApp();
        using var form = new Reactive.Registration();
        await Assert.That(((ICommand)form.Save).CanExecute(null)).IsFalse();
        form.Name = "  Grace  ";
        await Assert.That(((ICommand)form.Save).CanExecute(null)).IsTrue();
        await Assert.That(await form.Save.Execute()).IsEqualTo("Grace");
        form.Name = "";
        await Assert.That(((ICommand)form.Save).CanExecute(null)).IsFalse();
    });
}


