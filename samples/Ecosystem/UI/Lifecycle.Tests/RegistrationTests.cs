using ReactiveUI.Builder;
using ReactiveUI.Primitives.Concurrency;
using ReactiveUI.Testing;
using System.Windows.Input;
using ReactiveUI.Primitives.Signals;
using TUnit.Assertions;
using TUnit.Core;

namespace Book.UI.Tests;

public sealed class RegistrationTests
{
    /// <summary>The lean form gates save until its composed rule accepts the name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lean_Validation_GatesCommand() => await RxTest.AppBuilderTestAsync(async () =>
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithMainThreadScheduler(Sequencer.Immediate).WithCoreServices().BuildApp();
        using var form = new Registration();
        await Assert.That(((ICommand)form.Save).CanExecute(null)).IsFalse();
        form.Name = "  Ada  ";
        await Assert.That(((ICommand)form.Save).CanExecute(null)).IsTrue();
        await Assert.That(await form.Save.Execute()).IsEqualTo("Ada");
        form.Name = " ";
        await Assert.That(((ICommand)form.Save).CanExecute(null)).IsFalse();
    });

}

