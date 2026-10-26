using MQTTnet;
using MQTTnet.Rx.Client;
using MQTTnet.Server;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace BookListings.Industrial;
public static class Listing38
{
    public static async Task<string> RunAsync()
    {
        using var reservation = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        reservation.Start();
        var port = ((System.Net.IPEndPoint)reservation.LocalEndpoint).Port;
        reservation.Stop();
        return await RunOnPortAsync(port);
    }
    private static async Task<string> RunOnPortAsync(int port)
    {
        using var broker = new MqttServerFactory().CreateMqttServer(new MqttServerOptionsBuilder()
            .WithDefaultEndpoint().WithDefaultEndpointPort(port).Build());
        var subscribed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        broker.ClientSubscribedTopicAsync += _ => { subscribed.TrySetResult(); return Task.CompletedTask; };
        await broker.StartAsync();
        using var outgoing = new Subject<(string topic, string payload)>();
        var received = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var subscriber = Create.MqttClient()
            .WithClientOptions(options => options.WithTcpServer("127.0.0.1", port))
            .SubscribeToTopic("factory/+/telemetry/temperature")
            .Subscribe(message => received.TrySetResult(message.ApplicationMessage.ConvertPayloadToString()), received.SetException);
        await subscribed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var publisherClient = await Create.MqttClient()
            .WithClientOptions(options => options.WithTcpServer("127.0.0.1", port)).FirstAsync();
        using (publisherClient)
        using (var publisher = Observable.Return(publisherClient).PublishMessage(outgoing).Subscribe(_ => { }, received.SetException))
        {
            outgoing.OnNext(("factory/line1/telemetry/temperature", "21.4"));
            var payload = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));
            await broker.StopAsync();
            return payload;
        }
    }
}

