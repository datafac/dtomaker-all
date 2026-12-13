using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Memory;
using DataFac.Storage.Testing;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Testing.ModelsPackable;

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

    private static readonly TestBlobStore _dataStore = new TestBlobStore();

    private static readonly string stringValue = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private static readonly Octets binaryValue = new Octets(Enumerable.Range(0, 26).Select(x => (byte)x).ToArray());

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemoryPackString()
    {
        IPackable2<string> packableString = new Packable2String(stringValue);
        packableString = await packableString.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.PackedString
        {
            StringContent = packableString,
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
        var packableBinary = await new Packable2Octets(binaryValue).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.PackedOctets
        {
            BinaryContent = packableBinary,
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
    public async ValueTask<long> MemoryPackEntity()
    {
        var entity = new ModelsPackable.MemPack.Simple() { Field1 = 123456L, Field2 = null, Field3 = stringValue };
        entity.Freeze();
        var content = await new Packable2Entity<ISimple, Testing.ModelsPackable.MemPack.Simple>(entity).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.PackedEntity
        {
            Entity = content,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.MemPack.PackedEntity;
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
        var packableString = await new Packable2String(stringValue).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.PackedString
        {
            StringContent = packableString,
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
        var packableBinary = await new Packable2Octets(binaryValue).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.PackedOctets
        {
            BinaryContent = packableBinary,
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

    [Benchmark]
    public async ValueTask<long> NetStruxEntity()
    {
        var entity = new ModelsPackable.NetStrux.Simple() { Field1 = 123456L, Field2 = null, Field3 = stringValue };
        entity.Freeze();
        var content = await new Packable2Entity<ISimple, ModelsPackable.NetStrux.Simple>(entity).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.PackedEntity
        {
            Entity = content,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.NetStrux.PackedEntity;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }
}
