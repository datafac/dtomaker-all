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
public class Roundtrip08_PackableExternal
{
    private static readonly string externalString = new string(Enumerable.Range(0, 512).Select(x => (char)x).ToArray());
    private static readonly Octets externalBinary = new Octets(Enumerable.Range(0, 1024).Select(x => (byte)x).ToArray());

    public Roundtrip08_PackableExternal() => _checkValues = false;
    public Roundtrip08_PackableExternal(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    [Benchmark(Baseline = true)]
    public async ValueTask<long> PackUnpackString()
    {
        var stringContent = await (new PackableString(externalString)).Pack(_dataStore, CancellationToken.None);
        if (_checkValues)
        {
            var stringContent2 = await new PackableString(stringContent.Memory.Span).Unpack(_dataStore, CancellationToken.None);
            var stringValue2 = stringContent2.Value;
            if (stringValue2 != externalString) throw new Exception("Roundtrip entity string content != original");
        }
        return externalString.Length;
    }

    [Benchmark]
    public async ValueTask<long> PackUnpackBinary()
    {
        var binaryContent = await (new PackableOctets(externalBinary)).Pack(_dataStore, CancellationToken.None);
        if (_checkValues)
        {
            var binaryContent2 = await new PackableOctets(binaryContent.Memory.Span).Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != externalBinary) throw new Exception("Roundtrip entity binary content != original");
        }
        return externalString.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemoryPackString()
    {
        var stringContent = await (new PackableString(externalString)).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.PackedString
        {
            StringContent = stringContent,
        };
        orig.Freeze();
        var buffer = MemoryPackSerializer.Serialize<ModelsPackable.MemPack.PackedString>(orig);
        var copy = MemoryPackSerializer.Deserialize<ModelsPackable.MemPack.PackedString>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsPackable.MemPack.PackedString) throw new Exception("Roundtrip entity is not correct type!");
            // equality check does not require unpacking
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            var stringContent2 = await copy.StringContent.Unpack(_dataStore, CancellationToken.None);
            var stringValue2 = stringContent2.Value;
            if (stringValue2 != externalString) throw new Exception("Roundtrip entity string content != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemoryPackBinary()
    {
        var binaryContent = await (new PackableOctets(externalBinary)).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.PackedOctets
        {
            BinaryContent = binaryContent,
        };
        orig.Freeze();
        var buffer = MemoryPackSerializer.Serialize<ModelsPackable.MemPack.PackedOctets>(orig);
        var copy = MemoryPackSerializer.Deserialize<ModelsPackable.MemPack.PackedOctets>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsPackable.MemPack.PackedOctets) throw new Exception("Roundtrip entity is not correct type!");
            // equality check does not require unpacking
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            var binaryContent2 = await copy.BinaryContent.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != externalBinary) throw new Exception("Roundtrip entity binary content != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemBlox2String()
    {
        var stringContent = await (new PackableString(externalString)).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemBlox2.PackedString
        {
            StringContent = stringContent,
        };
        orig.Freeze();
        var buffer = orig.Serialize();
        var copy = ModelsPackable.MemBlox2.PackedString.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsPackable.MemBlox2.PackedString) throw new Exception("Roundtrip entity is not correct type!");
            // equality check does not require unpacking
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            var stringContent2 = await copy.StringContent.Unpack(_dataStore, CancellationToken.None);
            var stringValue2 = stringContent2.Value;
            if (stringValue2 != externalString) throw new Exception("Roundtrip entity content != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemBlox2Binary()
    {
        var binaryContent = await (new PackableOctets(externalBinary)).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemBlox2.PackedOctets
        {
            BinaryContent = binaryContent,
        };
        orig.Freeze();
        var buffer = orig.Serialize();
        var copy = ModelsPackable.MemBlox2.PackedOctets.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsPackable.MemBlox2.PackedOctets) throw new Exception("Roundtrip entity is not correct type!");
            // equality check does not require unpacking
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            var binaryContent2 = await copy.BinaryContent.Unpack(_dataStore, CancellationToken.None);
            var binaryValue2 = binaryContent2.Value;
            if (binaryValue2 != externalBinary) throw new Exception("Roundtrip entity content != original");
        }
        return buffer.Length;
    }

}
