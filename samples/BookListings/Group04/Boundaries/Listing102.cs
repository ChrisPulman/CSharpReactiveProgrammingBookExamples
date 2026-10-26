using CrissCross;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

public sealed class HomeViewModel : RxObject;
public sealed class DeviceViewModel : RxObject;
public sealed class HomeView : IViewFor<HomeViewModel>
{
    public HomeViewModel? ViewModel { get; set; }
    object? IViewFor.ViewModel { get => ViewModel; set => ViewModel = (HomeViewModel?)value; }
}
public sealed class DeviceView : IViewFor<DeviceViewModel>
{
    public DeviceViewModel? ViewModel { get; set; }
    object? IViewFor.ViewModel { get => ViewModel; set => ViewModel = (DeviceViewModel?)value; }
}

public static class NavigationComposition
{
    public static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<HomeView>();
        services.AddTransient<DeviceViewModel>();
        services.AddTransient<DeviceView>();
        services.AddSingleton<INavigationRegistry>(_ =>
        {
            var registry = new NavigationRegistry();
            registry.Register<HomeViewModel, HomeView>(
                createViewModel: provider => provider.GetRequiredService<HomeViewModel>(),
                createView: provider => provider.GetRequiredService<HomeView>());
            registry.Register<DeviceViewModel, DeviceView>(
                createViewModel: provider => provider.GetRequiredService<DeviceViewModel>(),
                createView: provider => provider.GetRequiredService<DeviceView>());
            return registry;
        });
        return services.BuildServiceProvider();
    }
}
