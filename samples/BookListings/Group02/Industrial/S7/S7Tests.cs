using TUnit.Core;
using TUnit.Assertions;
namespace BookListings.Industrial;
public class S7Tests
{
    [Test] public async Task Listing39_S7ProtocolRoundtrip() => await Assert.That(await Listing39.RunAsync()).IsEqualTo(21.5f);
}
