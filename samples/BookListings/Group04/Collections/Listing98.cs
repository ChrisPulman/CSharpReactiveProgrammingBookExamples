using System.Runtime;

namespace BookListings.Collections;

public static class HeapMaintenance
{
    public static void Compact()
    {
        // Reserve forced full collections for measured maintenance windows.
        GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
        GC.Collect(generation: 2, mode: GCCollectionMode.Forced, blocking: true, compacting: true);
    }
}

public sealed class HeapCompactionTests
{
    [Test, NotInParallel]
    public async Task Listing98_CompactOnceResetsAfterCollection()
    {
        HeapMaintenance.Compact();
        await Assert.That(GCSettings.LargeObjectHeapCompactionMode)
            .IsEqualTo(GCLargeObjectHeapCompactionMode.Default);
    }
}
