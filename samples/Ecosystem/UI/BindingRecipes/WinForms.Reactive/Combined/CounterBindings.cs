using ReactiveUI.Binding.Reactive;
using System.Windows.Forms;
namespace Book.BindingRecipes.Combined;
public static class CounterBindings
{
    public static IDisposable Connect(Book.Platforms.CounterViewModel model, Label count) =>
        model.BindOneWay(count, x => x.Count, x => x.Text, value => value.ToString());
}
