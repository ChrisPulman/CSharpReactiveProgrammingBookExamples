using Microsoft.AspNetCore.Components.Rendering;
using ReactiveUI;
using ReactiveUI.Blazor;
using System.Reactive.Disposables;
using System.Reactive.Linq;

namespace BookListings.Group03.Platforms;

public sealed class AlarmPanelViewModel : ReactiveObject
{
    private int _alarmCount;
    public int AlarmCount
    {
        get => _alarmCount;
        set => this.RaiseAndSetIfChanged(ref _alarmCount, value);
    }
}

public sealed class AlarmPanel : ReactiveComponentBase<AlarmPanelViewModel>
{
    private readonly CompositeDisposable _subscriptions = new();

    protected override void OnInitialized()
    {
        base.OnInitialized();
        // A renderer owns the component lifetime, including static HTML rendering.
        // Registering here also works before the first interactive OnAfterRender.
        _subscriptions.Add(ViewModel!.WhenAnyValue(vm => vm.AlarmCount)
            .DistinctUntilChanged()
            .Subscribe(count => { _ = InvokeAsync(StateHasChanged); }));
    }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "output");
        builder.AddContent(1, ViewModel!.AlarmCount);
        builder.CloseElement();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _subscriptions.Dispose();
        base.Dispose(disposing);
    }
}


