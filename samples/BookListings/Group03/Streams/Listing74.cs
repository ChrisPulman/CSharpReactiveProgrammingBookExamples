using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace BookListings.Streams;

public sealed class PumpRows
{
    private readonly Dictionary<string, PumpSummary> rows = new();
    public int UpdateCount { get; private set; }
    public IReadOnlyDictionary<string, PumpSummary> Rows => rows;
    public void Update(PumpSummary summary)
    {
        rows[summary.DeviceId] = summary;
        UpdateCount++;
    }
    public IDisposable Connect(IObservable<DeviceReading> readings, IScheduler uiScheduler) => readings
        .Where(static reading => reading.IsValid)
        .Select(static reading => new PumpSummary(reading.DeviceId, reading.Value))
        .DistinctUntilChanged()
        .ObserveOn(uiScheduler)
        .Subscribe(Update);
}
