using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;
using ReactiveUI.Validation.Abstractions;
using ReactiveUI.Validation.Contexts;
using ReactiveUI.Validation.Extensions;

namespace Book.UI;

/// <summary>A registration form that composes validation and owns its subscriptions.</summary>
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
    public ReactiveCommand<RxVoid, string> Save { get; }
    public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }

    public void Dispose()
    {
        Save.Dispose();
        _rule.Dispose();
        ValidationContext.Dispose();
    }
}
