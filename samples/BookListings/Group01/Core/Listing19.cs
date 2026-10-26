using ReactiveUI.Reactive;
using ReactiveUI.SourceGenerators;
namespace BookListings.Listing19;

public partial class DeviceEditorViewModel : ReactiveObject
{
    [Reactive] private string _deviceName = string.Empty;
    [Reactive] private bool _isDirty;

    [ReactiveCommand]
    private void Save()
    {
        IsDirty = false;
    }
}
