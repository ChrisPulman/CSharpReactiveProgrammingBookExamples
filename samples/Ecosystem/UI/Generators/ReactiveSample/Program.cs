using System.ComponentModel;
using ReactiveUI.Binding.Reactive;
using System.Reactive.Linq;

var model = new ManualPerson();
using var subscription = model.WhenChanged(x => x.Name).Subscribe(Console.WriteLine);
model.Name = "Grace";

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
