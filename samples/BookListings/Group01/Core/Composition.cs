using Splat;
using BookListings.Listing9;
namespace BookListings.Core;

public interface ISensorGateway { string Read(); }
public sealed class SensorGateway : ISensorGateway { public string Read() => "sensor online"; }
public static class Composition
{
    public static CompositionScope RegisterAndResolve() => new();
}

// The caller keeps the scope alive for the lifetime of the resolved objects.
public sealed class CompositionScope : IDisposable
{
    private readonly ModernDependencyResolver resolver = new();
    private readonly ShellViewModel shell = new();
    private bool disposed;

    public CompositionScope()
    {
        resolver.RegisterLazySingleton<ISensorGateway>(() => new SensorGateway());
        resolver.RegisterConstant(shell);
        resolver.Register(() => new DeviceListViewModel(shell), typeof(DeviceListViewModel));
        First = Resolve<ISensorGateway>();
        Second = Resolve<ISensorGateway>();
        ViewModel = Resolve<DeviceListViewModel>();
    }

    public ISensorGateway First { get; }
    public ISensorGateway Second { get; }
    public DeviceListViewModel ViewModel { get; }
    public T Resolve<T>() where T : class
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        return resolver.GetService<T>() ?? throw new InvalidOperationException($"{typeof(T).Name} is not registered.");
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        shell.Dispose();
        resolver.Dispose();
    }
}
