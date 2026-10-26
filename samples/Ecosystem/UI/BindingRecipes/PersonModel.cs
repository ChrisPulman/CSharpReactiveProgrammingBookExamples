using System.ComponentModel;
namespace Book.BindingRecipes;
public sealed class PersonModel : INotifyPropertyChanged
{
    private string _name = "Ada";
    public event PropertyChangedEventHandler? PropertyChanged;
    public string Name
    {
        get => _name;
        set { if (_name == value) return; _name = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name))); }
    }
}
public sealed class BindingLifetime : IDisposable
{
    private readonly IDisposable _edit;
    private readonly IDisposable _display;
    public BindingLifetime(IDisposable edit, IDisposable display) { _edit = edit; _display = display; }
    public void Dispose() { _display.Dispose(); _edit.Dispose(); }
}
