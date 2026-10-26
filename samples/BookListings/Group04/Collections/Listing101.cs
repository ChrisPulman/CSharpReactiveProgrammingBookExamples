using System.Collections.ObjectModel;
using System.Reactive.Linq;
using DynamicData;

namespace BookListings.Collections;

public enum TradeStatus { Live, Closed }
public sealed record Trade(long Id, TradeStatus Status, DateTimeOffset Timestamp);
public sealed class TradeRow(Trade trade) : IDisposable
{
    public long Id => trade.Id;
    public DateTimeOffset Timestamp => trade.Timestamp;
    public bool IsDisposed { get; private set; }
    public void Dispose() => IsDisposed = true;
}

public sealed class TradeBook : IDisposable
{
    private readonly SourceCache<Trade, long> _trades = new(static trade => trade.Id);
    private readonly IDisposable _cleanUp;
    public TradeBook()
    {
        _cleanUp = _trades.Connect()
            .Filter(static trade => trade.Status == TradeStatus.Live)
            .Transform(static trade => new TradeRow(trade))
            .DisposeMany()
            .SortAndBind(out ReadOnlyObservableCollection<TradeRow> rows,
                Comparer<TradeRow>.Create(static (left, right) => right.Timestamp.CompareTo(left.Timestamp)))
            .Subscribe();
        Rows = rows;
    }
    public ReadOnlyObservableCollection<TradeRow> Rows { get; }
    public void Replace(IEnumerable<Trade> trades) => _trades.Edit(cache =>
    {
        // Replace means removing keys absent from the new snapshot as well.
        cache.Clear();
        cache.AddOrUpdate(trades);
    });
    public void Dispose() { _cleanUp.Dispose(); _trades.Dispose(); }
}

public sealed class TradeBookTests
{
    [Test]
    public async Task Listing101_FiltersSortsReplacesAndDisposesRows()
    {
        using var book = new TradeBook();
        DateTimeOffset now = DateTimeOffset.UtcNow;
        book.Replace([new Trade(1, TradeStatus.Live, now), new Trade(2, TradeStatus.Closed, now),
            new Trade(3, TradeStatus.Live, now.AddSeconds(1))]);
        await Assert.That(string.Join(",", book.Rows.Select(static row => row.Id))).IsEqualTo("3,1");
        TradeRow removed = book.Rows[0];
        book.Replace([new Trade(4, TradeStatus.Live, now)]);
        await Assert.That(removed.IsDisposed).IsTrue();
        await Assert.That(book.Rows.Single().Id).IsEqualTo(4L);
        TradeRow retained = book.Rows[0];
        book.Dispose();
        await Assert.That(retained.IsDisposed).IsTrue();
    }
}
