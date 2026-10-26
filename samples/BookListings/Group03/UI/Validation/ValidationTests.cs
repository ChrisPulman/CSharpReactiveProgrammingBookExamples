using System.Reactive.Linq;
using ReactiveUI.Builder;
using TUnit.Core;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
namespace BookListings.UI;
public sealed class ValidationTests
{
    [Test]
    public async Task Listing65_ReactiveValidationTransitions()
    {
        ReactiveUI.Builder.RxAppBuilder.CreateReactiveUIBuilder()
            .WithCoreServices().BuildApp();
        using var login = new LoginViewModel();
        var states = new List<bool>();
        using var subscription = login.ValidationContext.Valid.Subscribe(states.Add);
        await Assert.That(states.Last()).IsFalse();
        login.UserName = "operator";
        login.Password = "short";
        await Assert.That(states.Last()).IsFalse();
        login.Password = "long-enough-password";
        await Assert.That(states.Last()).IsTrue();
        login.UserName = " ";
        await Assert.That(states.Last()).IsFalse();
    }
}


