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

