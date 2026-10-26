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

