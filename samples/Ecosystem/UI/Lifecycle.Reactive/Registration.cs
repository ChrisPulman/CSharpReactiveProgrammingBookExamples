using ReactiveUI.Reactive;
using ReactiveUI.Validation.Reactive.Abstractions;
using ReactiveUI.Validation.Reactive.Contexts;
using ReactiveUI.Validation.Reactive.Extensions;
using System.Reactive;

namespace Book.UI.Reactive;

/// <summary>The System.Reactive form composes validation using the Rx command identity.</summary>
public sealed class Registration : ReactiveObject, IValidatableViewModel, IDisposable
{
    private string _name = string.Empty;
    private readonly IDisposable _rule;
    public Registration()
    {
        ValidationContext = new ValidationContext();
        _rule = this.ValidationRule(x => x.Name, static x => !string.IsNullOrWhiteSpace(x), "A name is required.");
        Save = ReactiveCommand.Create(() => Name.Trim(), this.IsValid());
    }
    public IValidationContext ValidationContext { get; }
    public ReactiveCommand<Unit, string> Save { get; }
    public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }
    public void Dispose() { Save.Dispose(); _rule.Dispose(); ValidationContext.Dispose(); }
}
