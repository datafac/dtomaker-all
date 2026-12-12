using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Memory;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using MemoryPack;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Testing.PerfBench;

//[SimpleJob(RuntimeMoniker.Net80)]
//[SimpleJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Roundtrip07_PackableEmbedded
{
    private static readonly string embeddedString = new string(Enumerable.Range('0', 60).Select(x => (char)x).ToArray());
    private static readonly Octets embeddedBinary = new Octets(Enumerable.Range(0, 60).Select(x => (byte)x).ToArray());

    public Roundtrip07_PackableEmbedded() => _checkValues = false;
    public Roundtrip07_PackableEmbedded(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    [Benchmark(Baseline = true)]
    public async ValueTask<long> PackUnpack()
    {
        PackableString stringContent = await (new PackableString(embeddedString)).Pack(_dataStore, CancellationToken.None);
        PackableOctets binaryContent = await (new PackableOctets(embeddedBinary)).Pack(_dataStore, CancellationToken.None);
        if (_checkValues)
        {
            var stringContent2 = new PackableString(stringContent.Memory);
            stringContent2 = await stringContent2.Unpack(_dataStore, CancellationToken.None);
            var stringValue2 = stringContent2.Value;
            if (stringValue2 != embeddedString) throw new Exception("Roundtrip entity string content != original");
            var binaryContent2 = new PackableOctets(binaryContent.Memory);
            binaryContent2 = await binaryContent2.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != embeddedBinary) throw new Exception("Roundtrip entity binary content != original");
        }
        return embeddedString.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemoryPack()
    {
        PackableString stringContent = await (new PackableString(embeddedString)).Pack(_dataStore, CancellationToken.None);
        PackableOctets binaryContent = await (new PackableOctets(embeddedBinary)).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.Document
        {
            Name = "Name1",
            StringContent = stringContent,
            BinaryContent = binaryContent,
        };
        orig.Freeze();
        var buffer = MemoryPackSerializer.Serialize<ModelsPackable.MemPack.Document>(orig);
        var copy = MemoryPackSerializer.Deserialize<ModelsPackable.MemPack.Document>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsPackable.MemPack.Document) throw new Exception("Roundtrip entity is not correct type!");
            // equality check does not require unpacking
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            var stringContent2 = await copy.StringContent.Unpack(_dataStore, CancellationToken.None);
            var stringValue2 = stringContent2.Value;
            if (stringValue2 != embeddedString) throw new Exception("Roundtrip entity string content != original");
            var binaryContent2 = await copy.BinaryContent.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != embeddedBinary) throw new Exception("Roundtrip entity binary content != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> NetStrux()
    {
        PackableString stringContent = await (new PackableString(embeddedString)).Pack(_dataStore, CancellationToken.None);
        PackableOctets binaryContent = await (new PackableOctets(embeddedBinary)).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.Document
        {
            Name = "Name1",
            StringContent = stringContent,
            BinaryContent = binaryContent,
        };
        orig.Freeze();
        var buffer = orig.Serialize();
        var copy = ModelsPackable.NetStrux.Document.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsPackable.NetStrux.Document) throw new Exception("Roundtrip entity is not correct type!");
            // equality check does not require unpacking
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            var stringContent2 = await copy.StringContent.Unpack(_dataStore, CancellationToken.None);
            var stringValue2 = stringContent2.Value;
            if (stringValue2 != embeddedString) throw new Exception("Roundtrip entity content != original");
            var binaryContent2 = await copy.BinaryContent.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != embeddedBinary) throw new Exception("Roundtrip entity content != original");
        }
        return buffer.Length;
    }

}
