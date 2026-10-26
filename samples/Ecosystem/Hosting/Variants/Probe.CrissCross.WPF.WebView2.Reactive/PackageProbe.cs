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

