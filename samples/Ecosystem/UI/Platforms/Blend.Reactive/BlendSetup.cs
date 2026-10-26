using ReactiveUI.Reactive.Blend;
using Microsoft.Xaml.Behaviors;
using System.Windows;
namespace Book.Platforms;
public static class BlendSetup
{
    public static ObservableTrigger Attach(FrameworkElement element, IObservable<object> events, System.Windows.Controls.TextBlock output)
    {
        var trigger = new ObservableTrigger { Observable = events };
        trigger.Actions.Add(new ShowCountAction { Output = output });
        Interaction.GetTriggers(element).Add(trigger);
        return trigger;
    }
}


