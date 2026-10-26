using Book.UI.Generators;

public sealed class StandaloneBindingLessonTests
{
    /// <summary>Verifies binding works with ordinary notification objects without ReactiveUI inheritance.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Connect_ManualNotifications_UpdatesAndIgnoresDuplicates()
    {
        var model = new ManualPerson();
        var view = new NameDisplay();
        var notifications = 0;
        model.PropertyChanged += (_, _) => notifications++;
        using var binding = StandaloneBindingLesson.Connect(model, view);
        await Assert.That(view.Text).IsEqualTo("Ada");
        model.Name = "Grace";
        model.Name = "Grace";
        await Assert.That(view.Text).IsEqualTo("Grace");
        await Assert.That(notifications).IsEqualTo(1);
    }
}
