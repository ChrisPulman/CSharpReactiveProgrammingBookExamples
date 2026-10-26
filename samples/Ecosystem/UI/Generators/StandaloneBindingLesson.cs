using System.ComponentModel;
using ReactiveUI.Binding;

namespace Book.UI.Generators;

public sealed class ManualPerson : INotifyPropertyChanged
{
    private string _name = "Ada";
    public event PropertyChangedEventHandler? PropertyChanged;
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }
}

public static class StandaloneBindingLesson
{
    public static IDisposable Connect(ManualPerson model, NameDisplay display) =>
        model.BindOneWay(display, x => x.Name, x => x.Text);
}
