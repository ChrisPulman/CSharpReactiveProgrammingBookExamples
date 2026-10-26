using IoT.Driver.Serial.Reactive;
using System.Net;
using System.Net.Sockets;
using System.Reactive.Linq;
using System.Text;
using System.Reactive.Threading.Tasks;

namespace BookListings.Industrial;
public static class Listing36
{
    // SERIAL_PORT=COM3 enables real serial hardware; default is a TCP loopback device.
    public static async Task<string> RunAsync()
    {
        if (Environment.GetEnvironmentVariable("SERIAL_PORT") is { Length: > 0 } name)
        {
            using var port = new SerialPortRx(name, 115200);
            using var state = port.IsOpenObservable.DistinctUntilChanged().Subscribe(Console.WriteLine);
            var response = port.DataReceived.Buffer(3).Select(chars => new string(chars.ToArray())).FirstAsync().ToTask();
            await port.OpenAsync();
            port.WriteLine("AT");
            return await response.WaitAsync(TimeSpan.FromSeconds(5));
        }
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var accept = listener.AcceptTcpClientAsync();
        using var client = new TcpClientRx("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port);
        using var device = await accept;
        var result = new List<int>();
        using var subscription = client.BytesReceived.Subscribe(result.Add);
        await device.GetStream().WriteAsync(Encoding.ASCII.GetBytes("O"));
        var buffer = new byte[3];
        var count = await client.ReadAsync(buffer, 0, buffer.Length);
        await device.GetStream().WriteAsync(Encoding.ASCII.GetBytes("K\n"));
        while (count < buffer.Length)
        {
            count += await client.ReadAsync(buffer, 0, buffer.Length - count);
        }
        return Encoding.ASCII.GetString(result.Select(value => (byte)value).ToArray());
    }

    // Exercises the actual serial wrapper with the package's deterministic duplex connection.
    public static async Task<string> RunSerialLoopbackAsync()
    {
        using var pair = new InMemoryPortRxPair();
        var response = pair.First.DataReceived.Buffer(3)
            .Select(chars => new string(chars.ToArray())).FirstAsync().ToTask();
        await pair.First.OpenAsync();
        await pair.Second.OpenAsync();
        pair.Second.Write("O");
        pair.Second.Write("K\n");
        return await response.WaitAsync(TimeSpan.FromSeconds(5));
    }
}


