using CP.ReactiveUI.Primitives.Windows.Integrations;
using CP.ReactiveUI.Primitives.Windows.Integrations.Browser;
using CP.ReactiveUI.Primitives.Windows.Integrations.Citrix.Host;
using ReactiveUI.Primitives;
namespace Book.Windows.CoreAndIntegrations;
public static class IntegrationLesson
{
    // Execute on the browser owning STA thread; disposing this subscription does not dispose the browser.
    public static IDisposable Navigate(ExtendedWebBrowser browser, Uri address)
        => browser.NavigateOperation(address).Observe().Subscribe();
    // The injected adapter owns the installed SDK dependency. This function performs a read only.
    public static IDisposable ReadSession(ICitrixCcmHostSessionApi api, int sessionId, Action<CcmHostSessionInformationResult> receive)
        => api.GetSessionInfoOperation(sessionId).Observe().Subscribe(receive);
}
