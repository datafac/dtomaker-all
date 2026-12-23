using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using MemoryPack;
using System;
using System.Threading.Tasks;
using Testing.ModelsGeneric;


namespace Testing.PerfBench;

//[SimpleJob(RuntimeMoniker.Net80)]
//[SimpleJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Roundtrip05_Generic
{
    public Roundtrip05_Generic() => _checkValues = false;
    public Roundtrip05_Generic(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemoryPackA()
    {
        var orig = new ModelsGeneric.MemPack.MyCoupleA
        {
            Item1 = 123,
            Item2 = "abcdefghijklmnopqrstuvwxyz",
        };
        orig.Freeze();
        ReadOnlySpan<byte> buffer = MemoryPackSerializer.Serialize<ModelsGeneric.MemPack.MyCoupleA>(orig);
        var copy = MemoryPackSerializer.Deserialize<ModelsGeneric.MemPack.MyCoupleA>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsGeneric.MemPack.MyCoupleA) throw new Exception("Roundtrip entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemoryPackB()
    {
        var pair = new ModelsGeneric.MemPack.MyCoupleA()
        {
            Item1 = 123,
            Item2 = "abcdefghijklmnopqrstuvwxyz",
        };
        pair.Freeze();
        var orig = new ModelsGeneric.MemPack.MyCoupleB
        {
            Pair = new PackableEntity<ICouple<int, string>, ModelsGeneric.MemPack.MyCoupleA>(pair),
        };
        orig.Freeze();
        ReadOnlySpan<byte> buffer = MemoryPackSerializer.Serialize<ModelsGeneric.MemPack.MyCoupleB>(orig);
        var copy = MemoryPackSerializer.Deserialize<ModelsGeneric.MemPack.MyCoupleB>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsGeneric.MemPack.MyCoupleB) throw new Exception("Roundtrip entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemBlox2A()
    {
        var orig = new ModelsGeneric.MemBlox2.MyCoupleA
        {
            Item1 = 123,
            Item2 = "abcdefghijklmnopqrstuvwxyz",
        };
        orig.Freeze();
        var buffer = orig.Serialize();
        var copy = ModelsGeneric.MemBlox2.MyCoupleA.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsGeneric.MemBlox2.MyCoupleA) throw new Exception("Roundtrip entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemBlox2B()
    {
        var pair = new ModelsGeneric.MemBlox2.MyCoupleA()
        {
            Item1 = 123,
            Item2 = "abcdefghijklmnopqrstuvwxyz",
        };
        pair.Freeze();
        var orig = new ModelsGeneric.MemBlox2.MyCoupleB
        {
            Pair = new PackableEntity<ICouple<int, string>, ModelsGeneric.MemBlox2.MyCoupleA>(pair),
        };
        orig.Freeze();
        var buffer = orig.Serialize();
        var copy = ModelsGeneric.MemBlox2.MyCoupleB.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsGeneric.MemBlox2.MyCoupleB) throw new Exception("Roundtrip entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
    }

}
