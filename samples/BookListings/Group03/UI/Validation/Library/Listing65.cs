using ReactiveUI.SourceGenerators;
using ReactiveUI.Validation.Extensions;
using ReactiveUI.Validation.Helpers;

namespace BookListings.UI;

public partial class LoginViewModel : ReactiveValidationObject
{
    [Reactive] public partial string UserName { get; set; } = "";
    [Reactive] public partial string Password { get; set; } = "";
    public LoginViewModel()
    {
        this.ValidationRule(vm => vm.UserName, name => !string.IsNullOrWhiteSpace(name), "User name is required.");
        this.ValidationRule(vm => vm.Password, password => password is { Length: >= 12 }, "Password must contain at least 12 characters.");
    }
}

