using Book.UI.Generators;

public sealed class BindingLessonTests
{
    /// <summary>Verifies generated notifications update the bound target and disposal stops updates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Connect_ChangeAndDispose_UpdatesUntilDisposed()
    {
        var model = new PersonViewModel();
        var display = new NameDisplay();
        using var binding = BindingLesson.Connect(model, display);
        await Assert.That(display.Text).IsEqualTo("Ada");
        model.Name = "Grace";
        await Assert.That(display.Text).IsEqualTo("Grace");
        binding.Dispose();
        model.Name = "Katherine";
        await Assert.That(display.Text).IsEqualTo("Grace");
    }

    /// <summary>Verifies the generated property setter omits duplicate notifications.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Name_SameValue_DoesNotRaiseDuplicateNotification()
    {
        var model = new PersonViewModel();
        var notifications = 0;
        model.PropertyChanged += (_, _) => notifications++;
        model.Name = "Grace";
        model.Name = "Grace";
        await Assert.That(notifications).IsEqualTo(1);
    }
}
