# CrissCross.WPF.WebView2.Reactive: concrete UI recipe

Version: 5.0.1. Track: System.Reactive. Source: [src/CrissCross.WPF.WebView2/WebView2Wpf.cs](https://github.com/reactivemarbles/CrissCross/blob/v5.0.1/src/CrissCross.WPF.WebView2/WebView2Wpf.cs).

CreateBrowser constructs the wrapper with automatic unload disposal and normal zoom. Add it to a displayed WPF window, then await InitializeAsync from Loaded with an application-owned writable user-data directory. Expect Device dashboard and Tank: 85 °C. The method creates a real WebView2 environment, awaits its core, disables developer tools and the status bar, then renders HTML. Requires WebView2 Runtime. Surface initialization failures in the window event handler; recreate the browser for a new view lifetime.

```csharp
using Browser = CrissCross.Reactive.WPF.WebView2Wpf;
using Microsoft.Web.WebView2.Core;

namespace Hosting.PackageProbes;

public static class PackageProbe
{
    public static Browser CreateBrowser() => new() { AutoDispose = true, ZoomFactor = 1.0 };

    public static async Task InitializeAsync(Browser browser, string userDataFolder)
    {
        var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: userDataFolder);
        await browser.EnsureCoreWebView2Async(environment);
        browser.CoreWebView2.Settings.AreDevToolsEnabled = false;
        browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
        browser.NavigateToString("<html><body><h1>Device dashboard</h1><p>Tank: 85 °C</p></body></html>");
    }
}
```

Build from the Hosting directory:

```powershell
dotnet build "Variants/Probe.CrissCross.WPF.WebView2.Reactive/Probe.CrissCross.WPF.WebView2.Reactive.csproj"
```

Run control creation and updates on the platform UI thread (STA for WPF) after ReactiveUI startup and theme resource initialization. Resolve the host-owned DeviceSession and map readings into replacement view state; the host owns connection shutdown and the view owns subscriptions. This class library is not a UI entry point. No build or runtime verification was performed in this revision; displaying controls requires an executable platform application.

