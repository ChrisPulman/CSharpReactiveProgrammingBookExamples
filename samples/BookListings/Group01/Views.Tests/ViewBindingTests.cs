using System.Reactive.Concurrency;
using System.Windows;
using System.Windows.Threading;
using BookListings.Group01.Views;
using ReactiveUI.Reactive.Builder;
using TUnit.Core;
using TUnit.Assertions;

namespace BookListings.ViewTests;

public class ViewBindingTests
{
    private sealed record Snapshot(string ModelToView, string ViewToModel, string Status,
        string AfterUnload, string EditorToView, string EditorToModel, string EditorAfterUnload);

    [Test]
    public async Task Listings7And20_BindBothDirectionsAndDetachOnUnload()
    {
        var completion = new TaskCompletionSource<Snapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                _ = new Application();
                RxAppBuilder.CreateReactiveUIBuilder().WithWpf()
                    .WithMainThreadScheduler(ImmediateScheduler.Instance).BuildApp();
                using var model = new DeviceListViewModel();
                var list = new DeviceListView { ViewModel = model };
                list.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
                model.FilterText = "temperature";
                var modelToView = list.FilterTextBox.Text;
                list.FilterTextBox.Text = "pressure";
                var viewToModel = model.FilterText;
                list.RefreshButton.Command.Execute(null);
                Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                var status = list.StatusText.Text;
                list.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
                model.FilterText = "inactive";
                var afterUnload = list.FilterTextBox.Text;
                var editorModel = new DeviceEditorViewModel { DeviceName = "Sensor A" };
                var editor = new DeviceEditorView { ViewModel = editorModel };
                editor.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
                var editorToView = editor.DeviceNameTextBox.Text;
                editor.DeviceNameTextBox.Text = "Sensor B";
                var editorToModel = editorModel.DeviceName;
                editor.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
                editorModel.DeviceName = "Sensor C";
                completion.SetResult(new(modelToView, viewToModel, status, afterUnload,
                    editorToView, editorToModel, editor.DeviceNameTextBox.Text));
            }
            catch (Exception error) { completion.SetException(error); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        var snapshot = await completion.Task;
        await Assert.That(snapshot.ModelToView).IsEqualTo("temperature");
        await Assert.That(snapshot.ViewToModel).IsEqualTo("pressure");
        await Assert.That(snapshot.Status).IsEqualTo("Refreshed: pressure");
        await Assert.That(snapshot.AfterUnload).IsEqualTo("pressure");
        await Assert.That(snapshot.EditorToView).IsEqualTo("Sensor A");
        await Assert.That(snapshot.EditorToModel).IsEqualTo("Sensor B");
        await Assert.That(snapshot.EditorAfterUnload).IsEqualTo("Sensor B");
    }
}
