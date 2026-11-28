using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Storage.Testing;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Testing.PerfBench;

//[LargeJob(RuntimeMoniker.Net80)]
//[LargeJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Cloning03_Large
{
    public Cloning03_Large() => _checkValues = false;
    public Cloning03_Large(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    private static readonly string testValue1 = new string('A', 254);
    private static readonly string testValue2 = new string('B', 254);
    private static readonly string testValue3 = new string('C', 254);
    private static readonly string testValue4 = new string('D', 254);

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemoryPack()
    {
        var orig = new Testing.ModelsBasic.MemPack.Large();
        orig.Field1 = testValue1;
        orig.Field2 = testValue2;
        orig.Field3 = testValue3;
        orig.Field4 = testValue4;
        await orig.Pack(_dataStore, CancellationToken.None);
        var copy = orig.ShallowCopy() as Testing.ModelsBasic.MemPack.Large;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> MsgPack2()
    {
        var orig = new Testing.ModelsBasic.MsgPack2.Large();
        orig.Field1 = testValue1;
        orig.Field2 = testValue2;
        orig.Field3 = testValue3;
        orig.Field4 = testValue4;
        orig.Freeze();
        var copy = orig.ShallowCopy() as Testing.ModelsBasic.MsgPack2.Large;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> NetStrux()
    {
        var orig = new Testing.ModelsBasic.NetStrux.Large();
        orig.Field1 = testValue1;
        orig.Field2 = testValue2;
        orig.Field3 = testValue3;
        orig.Field4 = testValue4;
        await orig.Pack(_dataStore, CancellationToken.None);
        var copy = orig.ShallowCopy() as Testing.ModelsBasic.NetStrux.Large;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> MemBlocks()
    {
        var orig = new Testing.ModelsBasic.MemBlocks.Large();
        orig.Field1 = testValue1;
        orig.Field2 = testValue2;
        orig.Field3 = testValue3;
        orig.Field4 = testValue4;
        await orig.Pack(_dataStore, CancellationToken.None);
        var copy = orig.ShallowCopy() as Testing.ModelsBasic.MemBlocks.Large;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            await copy.Pack(_dataStore, CancellationToken.None);
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> JsonSystemText()
    {
        var orig = new Testing.ModelsBasic.JsonSystemText.Large();
        orig.Field1 = testValue1;
        orig.Field2 = testValue2;
        orig.Field3 = testValue3;
        orig.Field4 = testValue4;
        orig.Freeze();
        var copy = orig.ShallowCopy() as Testing.ModelsBasic.JsonSystemText.Large;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> JsonNewtonSoft()
    {
        var orig = new Testing.ModelsBasic.JsonNewtonSoft.Large();
        orig.Field1 = testValue1;
        orig.Field2 = testValue2;
        orig.Field3 = testValue3;
        orig.Field4 = testValue4;
        orig.Freeze();
        var copy = orig.ShallowCopy() as Testing.ModelsBasic.JsonNewtonSoft.Large;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }
}
