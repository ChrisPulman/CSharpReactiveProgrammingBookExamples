using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

public sealed class ListingTests
{
    [Test]
    public async Task Listing18_BridgesBothDirections()
    {
        var primitiveValues = new List<int>();
        using var primitiveSubscription = Listing18.ToPrimitives(R3.Observable.Return(42)).Subscribe(primitiveValues.Add);
        var r3Values = new List<int>();
        using var r3Subscription = R3.ObservableSubscribeExtensions.Subscribe(Listing18.ToR3(Signal.Emit(7)), r3Values.Add);
        await Assert.That(primitiveValues.ToArray()).IsEquivalentTo(new[] { 42 });
        await Assert.That(r3Values.ToArray()).IsEquivalentTo(new[] { 7 });
    }

    [Test]
    public async Task Listing22_EmitsEvenValues()
    {
        var values = new List<int>();
        Listing22.Run(values.Add);
        await Assert.That(values.ToArray()).IsEquivalentTo(Enumerable.Range(1, 16).Select(x => x * 2).ToArray());
    }

    [Test]
    public async Task Listing24_Emits42()
    {
        var values = new List<int>();
        Listing24.Run(values.Add);
        await Assert.That(values.ToArray()).IsEquivalentTo(new[] { 42 });
    }

    [Test]
    public async Task Listing25_EmitsAndRetainsCurrentState()
    {
        var values = new List<double>();
        var latest = Listing25.Run(values.Add);
        await Assert.That(values.ToArray()).IsEquivalentTo(new[] { 20.0, 21.5 });
        await Assert.That(latest).IsEqualTo(new DeviceState("press-1", 21.5));
    }

    [Test]
    public async Task Listing26_SavesAndPublishesResult()
    {
        var results = new List<string>();
        var faults = new List<string>();
        var savedId = await Listing26.RunAsync(results.Add, faults.Add);
        await Assert.That(savedId).IsEqualTo(7);
        await Assert.That(results.ToArray()).IsEquivalentTo(new[] { "saved 7" });
        await Assert.That(faults.Count).IsEqualTo(0);
    }
}
