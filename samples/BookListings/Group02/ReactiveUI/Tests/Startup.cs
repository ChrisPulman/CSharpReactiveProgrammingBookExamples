using ReactiveUI.Reactive.Builder;
using TUnit.Core;
namespace BookListings.ReactiveExamples.Tests;
public static class Startup
{
    [Before(Assembly)]
    public static void Initialize() => RxAppBuilder.CreateReactiveUIBuilder().WithCoreServices().BuildApp();
}
