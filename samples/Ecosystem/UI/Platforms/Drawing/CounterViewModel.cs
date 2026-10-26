using ReactiveUI;
using RxVoid = ReactiveUI.Primitives.RxVoid;
namespace Book.Platforms;
public sealed class CounterViewModel : ReactiveObject, IDisposable
{
    private int _count;
    public int Count { get => _count; private set => this.RaiseAndSetIfChanged(ref _count, value); }
    public ReactiveCommand<RxVoid, RxVoid> Increment { get; }
    public CounterViewModel() => Increment = ReactiveCommand.Create(() => { Count++; });
    public void Dispose() => Increment.Dispose();
}
