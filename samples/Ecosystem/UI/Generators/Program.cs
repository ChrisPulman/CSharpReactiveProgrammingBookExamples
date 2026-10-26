using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.SourceGenerators;

namespace Book.UI.Generators;

public partial class PersonViewModel : ReactiveObject
{
    [Reactive]
    public partial string Name { get; set; }

    public PersonViewModel() => Name = "Ada";
}

public sealed class NameDisplay
{
    public string Text { get; set; } = string.Empty;
}

public static class BindingLesson
{
    public static IDisposable Connect(PersonViewModel model, NameDisplay display) =>
        model.BindOneWay(display, x => x.Name, x => x.Text);
}

internal static class Program
{
    private static void Main()
    {
        var model = new PersonViewModel();
        var display = new NameDisplay();
        using var binding = BindingLesson.Connect(model, display);
        Console.WriteLine(display.Text);
        model.Name = "Grace";
        Console.WriteLine(display.Text);
    }
}
