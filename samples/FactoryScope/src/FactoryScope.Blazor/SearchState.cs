namespace FactoryScope.Blazor;

public sealed record SearchState(
    string Query,
    bool IsLoading,
    string Status,
    IReadOnlyList<string> Results)
{
    public static SearchState Empty { get; } = new(string.Empty, false, "Idle", Array.Empty<string>());
}
