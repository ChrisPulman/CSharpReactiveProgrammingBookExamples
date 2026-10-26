using System.Runtime;

namespace BookListings.Collections;

public static class AcquisitionWindow
{
    public static void Run(Action acquire)
    {
        GCLatencyMode previous = GCSettings.LatencyMode;
        try
        {
            GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;
            acquire();
        }
        finally { GCSettings.LatencyMode = previous; }
    }
}

public sealed class AcquisitionWindowTests
{
    [Test, NotInParallel]
    public async Task Listing96_RestoresLatencyAfterFailure()
    {
        GCLatencyMode previous = GCSettings.LatencyMode;
        await Assert.That(() => AcquisitionWindow.Run(() => throw new InvalidOperationException("sensor failed")))
            .Throws<InvalidOperationException>();
        await Assert.That(GCSettings.LatencyMode).IsEqualTo(previous);
    }
}
