using ReactiveUI.Binding.Reactive;
using System.Windows.Controls;
namespace Book.BindingRecipes.Combined;
public static class CounterBindings
{
    public static IDisposable Connect(Book.Platforms.CounterViewModel model, TextBlock count) =>
        model.BindOneWay(count, x => x.Count, x => x.Text, value => value.ToString());
}
