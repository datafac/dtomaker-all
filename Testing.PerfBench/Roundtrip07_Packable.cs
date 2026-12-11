using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Memory;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using MemoryPack;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Testing.PerfBench;

//[SimpleJob(RuntimeMoniker.Net80)]
//[SimpleJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Roundtrip07_Packable
{
    private static readonly string stringValue = new string('A', 1024);
    private static readonly Octets binaryValue = new Octets(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });

    public Roundtrip07_Packable() => _checkValues = false;
    public Roundtrip07_Packable(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    [Benchmark(Baseline = true)]
    public async ValueTask<long> PackUnpack()
    {
        Packable<string> stringContent = await (new Packable<string>(stringValue)).Pack(_dataStore, CancellationToken.None);
        Packable<Octets> binaryContent = await (new Packable<Octets>(binaryValue)).Pack(_dataStore, CancellationToken.None);
        if (_checkValues)
        {
            var stringContent2 = new Packable<string>(stringContent.Memory);
            stringContent2 = await stringContent2.Unpack(_dataStore, CancellationToken.None);
            var stringValue2 = stringContent2.Value;
            if (stringValue2 != stringValue) throw new Exception("Roundtrip entity string content != original");
            var binaryContent2 = new Packable<Octets>(binaryContent.Memory);
            binaryContent2 = await binaryContent2.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != binaryValue) throw new Exception("Roundtrip entity binary content != original");
        }
        return stringValue.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemoryPack()
    {
        Packable<string> stringContent = await (new Packable<string>(stringValue)).Pack(_dataStore, CancellationToken.None);
        Packable<Octets> binaryContent = await (new Packable<Octets>(binaryValue)).Pack(_dataStore, CancellationToken.None);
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
            if (stringValue2 != stringValue) throw new Exception("Roundtrip entity string content != original");
            var binaryContent2 = await copy.BinaryContent.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != binaryValue) throw new Exception("Roundtrip entity binary content != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> NetStrux()
    {
        Packable<string> stringContent = await (new Packable<string>(stringValue)).Pack(_dataStore, CancellationToken.None);
        Packable<Octets> binaryContent = await (new Packable<Octets>(binaryValue)).Pack(_dataStore, CancellationToken.None);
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
            if (stringValue2 != stringValue) throw new Exception("Roundtrip entity content != original");
            var binaryContent2 = await copy.BinaryContent.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != binaryValue) throw new Exception("Roundtrip entity content != original");
        }
        return buffer.Length;
    }

}
