using System.ComponentModel;
using ReactiveUI;

namespace Book.BindingRecipes.Core;

public sealed class AccountNamePolicy
{
    public string Normalize(string name) => name.Trim();
}

public sealed class AccountModel : IReactiveObject
{
    private readonly AccountNamePolicy _policy;
    private string _name = "";
    public AccountModel(AccountNamePolicy policy) => _policy = policy;
    public event PropertyChangingEventHandler? PropertyChanging;
    public event PropertyChangedEventHandler? PropertyChanged;
    public string Name
    {
        get => _name;
        set
        {
            var normalized = _policy.Normalize(value);
            if (_name == normalized) return;
            RaisePropertyChanging(new PropertyChangingEventArgs(nameof(Name)));
            _name = normalized;
            RaisePropertyChanged(new PropertyChangedEventArgs(nameof(Name)));
        }
    }
    public void RaisePropertyChanging(PropertyChangingEventArgs args) => PropertyChanging?.Invoke(this, args);
    public void RaisePropertyChanged(PropertyChangedEventArgs args) => PropertyChanged?.Invoke(this, args);
}

public static class CoreComposition
{
    public static string Rename(string proposedName)
    {
        var model = new AccountModel(new AccountNamePolicy());
        string observedName = "";
        model.PropertyChanged += (_, _) => observedName = model.Name;
        model.Name = proposedName;
        return observedName;
    }
}
