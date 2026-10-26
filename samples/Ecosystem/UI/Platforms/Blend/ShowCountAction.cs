using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
namespace Book.Platforms;
public sealed class ShowCountAction : TriggerAction<FrameworkElement>
{
    public TextBlock Output { get; set; } = new();
    protected override void Invoke(object parameter) => Output.Text = parameter?.ToString() ?? "";
}
