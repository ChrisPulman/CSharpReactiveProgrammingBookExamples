using System.Reactive.Concurrency;
using System.Reactive.Linq;

using ReactiveUI.Reactive;
using ReactiveUI.Binding.Reactive;

namespace BookListings.ReactiveExamples;

public sealed class Address : ReactiveObject
{
    private string _city = string.Empty;
    public string City { get => _city; set => this.RaiseAndSetIfChanged(ref _city, value); }
}
public sealed class PersonViewModel : ReactiveObject
{
    private string _name = string.Empty;
    private Address _address = new();
    public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }
    public Address Address { get => _address; set => this.RaiseAndSetIfChanged(ref _address, value); }
}
public sealed class Label : ReactiveObject
{
    private string _text = string.Empty;
    public string Text { get => _text; set => this.RaiseAndSetIfChanged(ref _text, value); }
}
public sealed class PersonView { public Label NameLabel { get; } = new(); }
public static class BindingExample
{
    public static IObservable<string> ObserveName(PersonViewModel viewModel) => viewModel.WhenChanged(x => x.Name);
    public static IObservable<string> ObserveCity(PersonViewModel viewModel) => viewModel.WhenChanged(x => x.Address.City);
    public static IDisposable BindName(PersonViewModel viewModel, PersonView view, IScheduler scheduler)
        => viewModel.BindOneWay(view, x => x.Name, x => x.NameLabel.Text, scheduler: scheduler);
}

