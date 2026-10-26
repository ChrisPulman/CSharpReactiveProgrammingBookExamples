using System;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Threading.Tasks;
using ReactiveUI.Reactive;
namespace BookListings.Listing5;

public interface IConnectionTester
{
    Task TestAsync(string host);
}

public sealed class TestConnectionViewModel : ReactiveObject, IDisposable
{
    private readonly CompositeDisposable disposables = new();
    private readonly IConnectionTester connectionTester;
    private readonly ObservableAsPropertyHelper<bool> isBusy;
    private string host = "";
    private string status = "";

    public TestConnectionViewModel(IConnectionTester connectionTester)
    {
        this.connectionTester = connectionTester;

        IObservable<bool> canTest = this.WhenAnyValue(vm => vm.Host)
            .Select(static host => !string.IsNullOrWhiteSpace(host));

        TestConnection = ReactiveCommand.CreateFromTask(TestConnectionAsync, canTest, outputScheduler: System.Reactive.Concurrency.ImmediateScheduler.Instance);
        disposables.Add(TestConnection);

        isBusy = TestConnection.IsExecuting.ToProperty(this, vm => vm.IsBusy);
        disposables.Add(isBusy);

        disposables.Add(TestConnection.ThrownExceptions
            .Subscribe(ex => Status = ex.Message));
    }

    public bool IsBusy => isBusy.Value;

    public string Host
    {
        get => host;
        set => this.RaiseAndSetIfChanged(ref host, value);
    }

    public string Status
    {
        get => status;
        private set => this.RaiseAndSetIfChanged(ref status, value);
    }

    public ReactiveCommand<Unit, Unit> TestConnection { get; }

    private async Task TestConnectionAsync()
    {
        await connectionTester.TestAsync(Host);
        Status = "Connected";
    }

    public void Dispose() => disposables.Dispose();
}

