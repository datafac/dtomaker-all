using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Memory;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Testing.PerfBench;

//[PackableJob(RuntimeMoniker.Net80)]
//[PackableJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Cloning04_Packable
{
    public Cloning04_Packable() => _checkValues = false;
    public Cloning04_Packable(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    private static readonly string stringValue = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private static readonly Octets binaryValue = new Octets(Enumerable.Range(0, 26).Select(x => (byte)x).ToArray());

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemoryPackString()
    {
        PackableString content = new PackableString(stringValue);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.PackedString
        {
            StringContent = content,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.MemPack.PackedString;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> MemoryPackBinary()
    {
        PackableOctets content = new PackableOctets(binaryValue);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.PackedOctets
        {
            BinaryContent = content,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.MemPack.PackedOctets;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> NetStruxString()
    {
        PackableString content = new PackableString(stringValue);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.PackedString
        {
            StringContent = content,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.NetStrux.PackedString;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> NetStruxBinary()
    {
        PackableOctets content = new PackableOctets(binaryValue);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.PackedOctets
        {
            BinaryContent = content,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.NetStrux.PackedOctets;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }
}
