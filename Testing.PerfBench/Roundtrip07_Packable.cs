using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using MemoryPack;
using System;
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
    private static readonly string testValue = new string('A', 1024);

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
        Packable<string> content = new Packable<string>(testValue);
        content = await content.Pack(_dataStore, CancellationToken.None);
        if (_checkValues)
        {
            var content2 = new Packable<string>(content.Memory);
            content2 = await content2.Unpack(_dataStore, CancellationToken.None);
            var value2 = content2.Value;
            if (value2 != testValue) throw new Exception("Roundtrip entity content != original");
        }
        return testValue.Length;
    }

    [Benchmark]
    public async ValueTask<long> MemoryPack()
    {
        Packable<string> content = new Packable<string>(testValue);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.Document
        {
            Name = "Name1",
            Content = content,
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
            var content2 = await copy.Content.Unpack(_dataStore, CancellationToken.None);
            var value2 = content2.Value;
            if (value2 != testValue) throw new Exception("Roundtrip entity content != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> NetStrux()
    {
        Packable<string> content = new Packable<string>(testValue);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.Document
        {
            Name = "Name1",
            Content = content,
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
            var content2 = await copy.Content.Unpack(_dataStore, CancellationToken.None);
            var value2 = content2.Value;
            if (value2 != testValue) throw new Exception("Roundtrip entity content != original");
        }
        return buffer.Length;
    }

}
