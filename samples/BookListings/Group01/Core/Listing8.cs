using System;
using System.Reactive.Disposables;
using System.Reactive.Linq;
namespace BookListings.Listing8;

public sealed class ConnectionMonitor : IDisposable
{
    private readonly CompositeDisposable disposables = new();

    public ConnectionMonitor(IObservable<bool> connectionStream, Action<bool>? report = null)
    {
        disposables.Add(connectionStream
            .DistinctUntilChanged()
            .Subscribe(report ?? (isConnected => Console.WriteLine($"Connected: {isConnected}"))));
    }

    public void Dispose() => disposables.Dispose();
}


