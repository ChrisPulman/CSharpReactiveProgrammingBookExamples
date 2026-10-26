using ReactiveUI.Binding.Reactive;
using ReactiveUI.Binding.Reactive.Builder;
using ReactiveUI.Binding.Reactive.WinForms.Builder;
using System.Windows.Forms;
namespace Book.BindingRecipes;
public static class PersonBindings
{
    public static void Configure() => RxBindingBuilder.CreateReactiveUIBindingBuilder().WithWinForms().BuildApp();
    // The screen owns this lifetime. Create controls and connect them on the UI thread.
    public static IDisposable Connect(PersonModel model, TextBox editor, Label preview) =>
        new BindingLifetime(model.BindTwoWay(editor, x => x.Name, x => x.Text),
            model.BindOneWay(preview, x => x.Name, x => x.Text));
}
