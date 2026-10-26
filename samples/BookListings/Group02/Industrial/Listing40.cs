using IoT.Driver.Serial.Reactive;
using IoT.Driver.ModbusRx.Reactive.Device;
using IoT.Driver.ModbusRx.Reactive.Data;
using System.Net;
using System.Net.Sockets;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;

namespace BookListings.Industrial;
public static class Listing40
{
    public static async Task<ushort> RunAsync()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var slave = ModbusTcpSlave.CreateTcp(1, listener);
        slave.DataStore = DataStoreFactory.CreateDefaultDataStore();
        // Modbus wire address 0 maps to index 1 in the library's data store.
        slave.DataStore.HoldingRegisters[1] = 724;
        var listening = slave.ListenAsync();
        using var client = new TcpClientRx("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port);
        using var master = ModbusIpMaster.CreateIp(client);
        var value = await Observable.Range(0, 2)
            .Select(_ => Observable.FromAsync(() => master.ReadHoldingRegistersAsync(1, 0, 1)))
            .Concat() // serialize requests on one transport
            .Select(registers => registers[0]).DistinctUntilChanged().SingleAsync().ToTask();
        slave.Dispose();
        try { await listening; }
        catch (SocketException) { } // stopping the listener ends AcceptTcpClientAsync
        catch (ObjectDisposedException) { }
        return value;
    }
}
