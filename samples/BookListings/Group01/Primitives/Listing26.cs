using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public static class Listing26
{
    private static Task<int> SaveAsync(CancellationToken cancellationToken) => Task.FromResult(7);

    public static async Task<int> RunAsync(Action<string> write, Action<string> writeError)
    {
        using var canSave = new StateSignal<bool>(true);
        using var save = new CommandSignal<int>(SaveAsync, canSave.Changed);
        using IDisposable results = save.Results.Subscribe(id => write($"saved {id}"));
        using IDisposable faults = save.Faults.Subscribe(error => writeError(error.Message));
        return await save.ExecuteAsync(CancellationToken.None).ConfigureAwait(false);
    }
}
