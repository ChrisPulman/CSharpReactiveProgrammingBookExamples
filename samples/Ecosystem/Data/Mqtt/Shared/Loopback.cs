using System.Net;
using System.Net.Sockets;
using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;
#if REACTIVE_TRACK
using MQTTnet.Rx.Client.Reactive;
using MQTTnet.Rx.Server.Reactive;
#else
using MQTTnet.Rx.Client;
using MQTTnet.Rx.Server;
#endif

namespace Book.Mqtt;

public sealed record Delivery(string Topic, string Payload, MqttQualityOfServiceLevel Qos, int Connections);

public static class Loopback
{
    public static async Task<Delivery> RunAsync(string payload, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        // Reserve an ephemeral port briefly; each test owns its broker and topic.
        using var reservation = new TcpListener(IPAddress.Loopback, 0);
        reservation.Start();
        var port = ((IPEndPoint)reservation.LocalEndpoint).Port;
        reservation.Stop();
        var serverFactory = new MqttServerFactory();
        using var server = serverFactory.CreateMqttServer(new MqttServerOptionsBuilder()
            .WithDefaultEndpoint().WithDefaultEndpointBoundIPAddress(IPAddress.Loopback)
            .WithDefaultEndpointPort(port).Build());
        var connections = 0;
        using var connectionSubscription = server.ClientConnected().Subscribe(new ActionObserver<ClientConnectedEventArgs>(_ => Interlocked.Increment(ref connections)));
        await server.StartAsync().WaitAsync(cancellationToken);
        try
        {
            using var client = new MqttClientFactory().CreateMqttClient();
            var received = new TaskCompletionSource<Delivery>(TaskCreationOptions.RunContinuationsAsynchronously);
            var topic = $"book/temperature/{Guid.NewGuid():N}";
            using var messages = client.ApplicationMessageReceived().Subscribe(new ActionObserver<MqttApplicationMessageReceivedEventArgs>(args =>
            {
                var snapshot = args.ToReceivedMqttMessage();
                received.TrySetResult(new Delivery(snapshot.Topic, snapshot.Payload, snapshot.QualityOfService, Volatile.Read(ref connections)));
            }, error => received.TrySetException(error)));
            await client.ConnectAsync(new MqttClientOptionsBuilder().WithTcpServer("127.0.0.1", port)
                .WithClientId($"book-{Guid.NewGuid():N}").Build(), cancellationToken);
            // Wait for SUBACK before publishing: an attached event observer alone does not subscribe at the broker.
            await client.SubscribeAsync(new MqttClientSubscribeOptionsBuilder().WithTopicFilter(builder =>
                builder.WithTopic(topic).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)).Build(), cancellationToken);
            await client.PublishAsync(new MqttApplicationMessageBuilder().WithTopic(topic).WithPayload(payload)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce).Build(), cancellationToken);
            var delivery = await received.Task.WaitAsync(cancellationToken);
            await client.DisconnectAsync(new MqttClientDisconnectOptionsBuilder().Build(), cancellationToken);
            return delivery;
        }
        finally
        {
            await server.StopAsync();
        }
    }
}

internal sealed class ActionObserver<T>(Action<T> next, Action<Exception>? error = null) : IObserver<T>
{
    public void OnNext(T value) => next(value);
    public void OnError(Exception exception) => error?.Invoke(exception);
    public void OnCompleted() { }
}
