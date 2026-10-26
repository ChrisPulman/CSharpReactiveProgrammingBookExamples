using IoT.Driver.S7PlcRx.Reactive;
using IoT.Driver.Core;
using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Rx.Client;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Text.Json;

namespace BookListings.Streams;

public sealed class S7TemperaturePublisher : IDisposable
{
    private readonly IDisposable subscription;

    // The caller owns the PLC/client lifetimes.
    public S7TemperaturePublisher(IRxS7 plc, IObservable<IMqttClient> mqtt, IScheduler scheduler,
        Action<Exception> onError) : this(Register(plc), mqtt, scheduler, onError) { }

    // This seam allows deterministic temperature input without a physical S7 PLC.
    public S7TemperaturePublisher(IObservable<float> temperatures, IObservable<IMqttClient> mqtt,
        IScheduler scheduler, Action<Exception> onError)
    {
        // Report terminal PLC failures before the MQTT extension's reconnect retry boundary.
        var safeTemperatures = temperatures.Catch<float, Exception>(exception =>
        {
            onError(exception);
            return Observable.Empty<float>();
        });
        subscription = mqtt.PublishMessage(Messages(safeTemperatures, scheduler),
                MqttQualityOfServiceLevel.AtLeastOnce, retain: false)
            .Subscribe(_ => { }, onError);
    }

    private static IObservable<float> Register(IRxS7 plc)
    {
        TagOperations.AddUpdateTagItem(plc, typeof(float), "Line1Temperature", "DB1.DBD0");
        return plc.Observe(new LogicalTagKey<float>("Line1Temperature"));
    }

    public static IObservable<(string topic, string payLoad)> Messages(
        IObservable<float> temperatures, IScheduler scheduler) => temperatures
        .Where(value => value is > -50 and < 250)
        .Sample(TimeSpan.FromSeconds(1), scheduler)
        .Select(value => ("factory/line1/temperature", JsonSerializer.Serialize(new
        {
            value,
            utc = scheduler.Now
        })));

    public void Dispose() => subscription.Dispose();
}
