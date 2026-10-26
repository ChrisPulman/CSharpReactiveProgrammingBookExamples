using ReactiveUI.Builder;
namespace Book.Platforms;
public static class Startup
{
    public static void ConfigureServer() => RxAppBuilder.CreateReactiveUIBuilder().WithBlazor().BuildApp();
    public static void ConfigureWebAssembly() => RxAppBuilder.CreateReactiveUIBuilder().WithBlazorWasmScheduler().BuildApp();
}
