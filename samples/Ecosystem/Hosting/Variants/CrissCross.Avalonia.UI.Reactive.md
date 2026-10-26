# CrissCross.Avalonia.UI.Reactive: concrete UI recipe

Version: 5.0.1. Track: System.Reactive. Source: [src/CrissCross.Avalonia.UI/Controls/SearchBox/SearchBox.cs](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross.Avalonia.UI/Controls/SearchBox/SearchBox.cs).

CreateSearchBox constructs a real SearchBox with a placeholder and submitted query snapshot. Place the returned control in a Avalonia view after platform startup and theme resources have loaded. Call ShowResults(search, "valve", 3) after the application lookup finishes, then inspect QueryState.SubmittedText and QueryState.ResultCount. The control projects search state; the application owns the lookup. Assign a new QueryState each time.

```csharp
using Controls = CrissCross.Reactive.Avalonia.UI.Controls;
using State = CrissCross.Reactive;

namespace Hosting.PackageProbes;

public static class PackageProbe
{
    public static Controls.SearchBox CreateSearchBox() => new()
    {
        PlaceholderText = "Search devices",
        QueryState = new State.SearchQueryState(text: "pump", submittedText: "pump", resultCount: 2),
    };

    public static void ShowResults(Controls.SearchBox search, string query, int count)
    {
        search.QueryState = new State.SearchQueryState(text: query, submittedText: query, resultCount: count);
    }
}
```

Build from the Hosting directory:

```powershell
dotnet build "Variants/Probe.CrissCross.Avalonia.UI.Reactive/Probe.CrissCross.Avalonia.UI.Reactive.csproj"
```

Run control creation and updates on the platform UI thread (STA for WPF) after ReactiveUI startup and theme resource initialization. Resolve the host-owned DeviceSession and map readings into replacement view state; the host owns connection shutdown and the view owns subscriptions. This class library is not a UI entry point. No build or runtime verification was performed in this revision; displaying controls requires an executable platform application.

