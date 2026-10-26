using System.IO;
using BookListings.Group01.Views;
using TUnit.Assertions;
using TUnit.Core;

namespace BookListings.ViewTests;

public class DeviceEditorViewTests
{
    [Test]
    public async Task Listing20_ReleasedGeneratorEmitsTypedWpfInterceptor()
    {
        var source = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "BindTwoWayDispatch.generated.txt"));
        await Assert.That(source.Contains("InterceptsLocation", StringComparison.Ordinal)).IsTrue();
        await Assert.That(source.Contains("__Intercept_BindTwoWay_", StringComparison.Ordinal)).IsTrue();
        await Assert.That(source.Contains("DeviceEditorViewModel source", StringComparison.Ordinal)).IsTrue();
        await Assert.That(source.Contains("DeviceNameTextBox.Text", StringComparison.Ordinal)).IsTrue();
        await Assert.That(source.Contains("TextBox.TextProperty", StringComparison.Ordinal)).IsTrue();
        await Assert.That(typeof(DeviceEditorView).Assembly.GetReferencedAssemblies()
            .Any(reference => reference.Name == "ReactiveUI.Binding.Reactive")).IsTrue();
    }
}

