using ReactiveUI.Reactive.Builder;
namespace Book.Platforms;
public static class DrawingSetup
{
    public static void Configure() => ((IReactiveUIBuilder)RxAppBuilder.CreateReactiveUIBuilder().WithCoreServices()).WithDrawing().BuildApp();
}
