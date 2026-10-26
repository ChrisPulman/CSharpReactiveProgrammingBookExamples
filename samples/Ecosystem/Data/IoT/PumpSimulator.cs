using System.Buffers.Binary;
using IoT.Driver.Core;

namespace Book.Data.IoT;

public sealed class PumpSimulator
{
    public LogicalTagKey<int> Speed { get; } = new("Pump.Speed");
    public SimulatorLogicalTagClient Client { get; }

    public PumpSimulator()
    {
        var tag = new LogicalTag(Speed.Name, "memory:0", "Int32");
        var address = new TagTransportAddress("pump", "registers", "little-endian", TagTransferAccess.Read, "", 0, 4);
        var binding = SimulatorTagBinding.Create<int>(tag, address,
            static bytes => BinaryPrimitives.ReadInt32LittleEndian(bytes.ToArray()),
            static value =>
            {
                var bytes = new byte[4];
                BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
                return bytes;
            });
        Client = new SimulatorLogicalTagClient([binding], new SimulatorMemoryImage(),
            new TagTransferPlanner(new TagTransferCapabilities(64, 16)));
    }
}
