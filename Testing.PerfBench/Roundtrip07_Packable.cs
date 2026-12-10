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
    public Roundtrip07_Packable() => _checkValues = false;
    public Roundtrip07_Packable(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemoryPack()
    {
        string value = new string('A', 1024);
        Packable<string> content = new Packable<string>(value);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.Document
        {
            Name = "Name1",
            Content = content,
        };
        orig.Freeze();
        ReadOnlySpan<byte> buffer = MemoryPackSerializer.Serialize<ModelsPackable.MemPack.Document>(orig);
        var copy = MemoryPackSerializer.Deserialize<ModelsPackable.MemPack.Document>(buffer);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsPackable.MemPack.Document) throw new Exception("Roundtrip entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
    }

    [Benchmark]
    public async ValueTask<long> NetStrux()
    {
        string value = new string('A', 1024);
        Packable<string> content = new Packable<string>(value);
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
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return buffer.Length;
    }

}
