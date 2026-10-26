using ReactiveUI.Binding.Reactive;
using ReactiveUI.Binding.Reactive.Builder;
using ReactiveUI.Binding.Reactive.Avalonia.Builder;
using Avalonia.Controls;
namespace Book.BindingRecipes;
public static class PersonBindings
{
    public static void Configure() => RxBindingBuilder.CreateReactiveUIBindingBuilder().WithAvalonia().BuildApp();
    // The screen owns this lifetime. Create controls and connect them on the UI thread.
    public static IDisposable Connect(PersonModel model, TextBox editor, TextBlock preview) =>
        new BindingLifetime(model.BindTwoWay(editor, x => x.Name, x => x.Text),
            model.BindOneWay(preview, x => x.Name, x => x.Text));
}
