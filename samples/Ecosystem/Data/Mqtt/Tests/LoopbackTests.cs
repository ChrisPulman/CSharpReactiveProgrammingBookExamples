using Book.Mqtt;
using MQTTnet.Protocol;

public sealed class LoopbackTests
{
    /// <summary>Checks a real loopback broker delivers the subscribed QoS 1 payload.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RunAsync_Publishes_DeliversPayload(CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        var delivery = await Loopback.RunAsync("21.5", timeout.Token);
        await Assert.That(delivery.Payload).IsEqualTo("21.5");
        await Assert.That(delivery.Topic.StartsWith("book/temperature/", StringComparison.Ordinal)).IsTrue();
        await Assert.That(delivery.Qos).IsEqualTo(MqttQualityOfServiceLevel.AtLeastOnce);
        await Assert.That(delivery.Connections).IsEqualTo(1);
    }

    /// <summary>Checks cancellation prevents broker startup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RunAsync_Cancelled_Throws()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        await Assert.That(async () => { await Loopback.RunAsync("21.5", cancellation.Token); }).Throws<OperationCanceledException>();
    }
}
