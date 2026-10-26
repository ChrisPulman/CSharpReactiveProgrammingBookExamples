# AICS.Windows.Controls.ColorPicker: source-only control recipe

Source tag: v5.0.1. [Control source](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross.WPF.UI/Controls/ColorSelector/AlphaSlider.xaml.cs). No matching 5.0.1 published package was established in the revision's release inventory. The source-only probe is supplied as code to include in a platform application, not as proof of a NuGet artifact.

CreateAlphaSlider instantiates the tagged source control, sets its alpha step and selects a half-transparent blue. Place it in a WPF window, then call SelectOpaqueBlue and inspect SelectedColor.A changing from 128 to 255. PickerControlBase exposes SelectedColor and a routed ColorChanged event. Register handlers when the view activates and remove them when it deactivates. The project filename is AICS.Windows.Controls.ColorPicker.csproj; its source namespace is CrissCross.WPF.UI.

```csharp
using Picker = CrissCross.WPF.UI.AlphaSlider;
using System.Windows.Media;

namespace Hosting.PackageProbes;

public static class PackageProbe
{
    public static Picker CreateAlphaSlider() => new()
    {
        SmallChange = 0.05,
        SelectedColor = Color.FromArgb(128, 55, 126, 184),
    };

    public static void SelectOpaqueBlue(Picker picker)
    {
        picker.SelectedColor = Color.FromArgb(255, 55, 126, 184);
    }
}
```

Use a ProjectReference to the tagged source project in a platform application, preserving its dependency props and supported target frameworks:

```xml
<ProjectReference Include="PATH-TO-CRISSCROSS/src/CrissCross.WPF.UI/Controls/ColorSelector/AICS.Windows.Controls.ColorPicker.csproj" />
```

The nested ColorPicker project declares net48, net6.0-windows10.0.17763 and net7.0-windows10.0.17763. Check its legacy dependency/resource build in the source solution before copying the recipe into an application. The source declaration does not establish that this nested project builds independently.

Resolve the chapter's host-owned DeviceSession and map each accepted reading into replacement UI state on the platform UI thread. Keep the physical connection host-scoped and handlers or subscriptions view-scoped. WPF creation requires STA. No build, deployment or runtime verification was performed for this source-only recipe.

