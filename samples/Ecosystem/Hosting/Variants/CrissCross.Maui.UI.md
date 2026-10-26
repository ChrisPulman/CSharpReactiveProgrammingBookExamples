# CrissCross.Maui.UI: source-only control recipe

Source tag: v5.0.1. [Control source](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross.Maui.UI/Controls/ProcessValueIndicator.cs). No matching 5.0.1 published package was established in the revision's release inventory. The source-only probe is supplied as code to include in a platform application, not as proof of a NuGet artifact.

CreateIndicator loads real MAUI theme resources and constructs a ProcessValueIndicator with an inclusive high alarm limit of 80. Pass Application.Resources, place the returned indicator in a MAUI page, and inspect StatusText showing High alarm. ShowNormal replaces the whole snapshot with a reading of 79; expect Normal. The platform-neutral ProcessValueState computes the alarm, while the control projects the label, display value, range and status.

```csharp
using CrissCross;
using CrissCross.Maui.UI;
using CrissCross.Maui.UI.Controls;
using Microsoft.Maui.Controls;

namespace Hosting.PackageProbes;

public static class PackageProbe
{
    public static ProcessValueIndicator CreateIndicator(ResourceDictionary resources)
    {
        resources.UseCrissCrossMauiUiResources();
        return new ProcessValueIndicator
        {
            State = new ProcessValueState("Tank", 85, "°C", 0, 100, null, 80),
        };
    }

    public static void ShowNormal(ProcessValueIndicator indicator)
    {
        indicator.State = new ProcessValueState("Tank", 79, "°C", 0, 100, null, 80);
    }
}
```

Use a ProjectReference to the tagged source project in a platform application, preserving its dependency props and supported target frameworks:

```xml
<ProjectReference Include="PATH-TO-CRISSCROSS/src/CrissCross.Maui.UI/CrissCross.Maui.UI.csproj" />
```

Use a MAUI-capable SDK and workload; initialize the application and its resources before constructing controls.

Resolve the chapter's host-owned DeviceSession and map each accepted reading into replacement UI state on the platform UI thread. Keep the physical connection host-scoped and handlers or subscriptions view-scoped. WPF creation requires STA. No build, deployment or runtime verification was performed for this source-only recipe.

