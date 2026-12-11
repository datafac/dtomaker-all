using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Memory;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using System;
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

    private static readonly string testValue1 = new string('A', 254);
    private static readonly string testValue2 = new string('B', 254);
    private static readonly string testValue3 = new string('C', 254);
    private static readonly string testValue4 = new string('D', 254);

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemoryPack()
    {
        string value = new string('A', 1024);
        Packable<string> content = new Packable<string>(value);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemPack.Document
        {
            Name = "Name1",
            StringContent = content,
            BinaryContent = new Packable<Octets>(new Octets(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 })),
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.MemPack.Document;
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
        string value = new string('A', 1024);
        Packable<string> content = new Packable<string>(value);
        content = await content.Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.NetStrux.Document
        {
            Name = "Name1",
            StringContent = content,
            BinaryContent = new Packable<Octets>(new Octets(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 })),
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.NetStrux.Document;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }
}
