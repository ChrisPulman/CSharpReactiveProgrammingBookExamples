using IoT.Driver.Core;
using IoT.Driver.S7PlcRx.Reactive;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using IoT.Driver.S7PlcRx.Mock;
namespace BookListings.Industrial;
public static class Listing39
{
    public static async Task<float> RunAsync()
    {
        var ip = Environment.GetEnvironmentVariable("PLC_IP") ?? "127.0.0.1";
        using var simulator = new ManagedS7Server();
        if (ip == "127.0.0.1")
        {
            // REAL is big endian on an S7: 0x41ac0000 = 21.5.
            var data = new byte[] { 0x41, 0xac, 0, 0, 1, 0, 0, 0 };
            simulator.Memory.Register(S7MemoryArea.DataBlock, 1, data);
            simulator.Start(ip);

        }
        using IRxS7 plc = S71500.Create(ip, 0, 1, null, 25);
        TagOperations.AddUpdateTagItem(plc, typeof(float), "Temperature", "DB1.DBD0");
        TagOperations.AddUpdateTagItem(plc, typeof(bool), "Running", "DB1.DBX4.0");
        using var running = plc.Observe(new LogicalTagKey<bool>("Running"))
            .DistinctUntilChanged().Subscribe(Console.WriteLine);
        return await plc.Observe(new LogicalTagKey<float>("Temperature"))
            .Sample(TimeSpan.FromSeconds(1)).FirstAsync().ToTask()
            .WaitAsync(TimeSpan.FromSeconds(15));
    }
}
