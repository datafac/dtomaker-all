using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Storage.Testing;
using DTOMaker.Runtime.MsgPack2;
using MemoryPack;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Testing.PerfBench;

//[LargeJob(RuntimeMoniker.Net80)]
//[LargeJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Roundtrip06_Large
{
    public Roundtrip06_Large() => _checkValues = false;
    public Roundtrip06_Large(bool checkValues) => _checkValues = checkValues;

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
        await orig.Pack(_dataStore, CancellationToken.None);
        var buffer = MemoryPackSerializer.Serialize<Testing.ModelsBasic.MemPack.Large>(orig);
        var copy = MemoryPackSerializer.Deserialize<Testing.ModelsBasic.MemPack.Large>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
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
        var buffer = orig.SerializeToMessagePack<Testing.ModelsBasic.MsgPack2.Large>();
        var copy = buffer.DeserializeFromMessagePack<Testing.ModelsBasic.MsgPack2.Large>();
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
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
        var buffer = orig.SerializeSync();
        var copy = Testing.ModelsBasic.NetStrux.Large.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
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
        var buffer = orig.SerializeSync();
        var copy = new Testing.ModelsBasic.MemBlocks.Large(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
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
        string buffer = DTOMaker.Runtime.JsonSystemText.SerializationHelpers.SerializeToJson(orig);
        var copy = DTOMaker.Runtime.JsonSystemText.SerializationHelpers.DeserializeFromJson<Testing.ModelsBasic.JsonSystemText.Large>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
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
        string buffer = DTOMaker.Runtime.JsonNewtonSoft.SerializationHelpers.SerializeToJson(orig);
        var copy = DTOMaker.Runtime.JsonNewtonSoft.SerializationHelpers.DeserializeFromJson<Testing.ModelsBasic.JsonNewtonSoft.Large>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
    }
}
