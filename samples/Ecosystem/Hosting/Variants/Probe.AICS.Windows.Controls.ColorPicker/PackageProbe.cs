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

