using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using System;
using System.Threading.Tasks;
using Testing.ModelsGeneric;


namespace Testing.PerfBench;

//[SimpleJob(RuntimeMoniker.Net80)]
//[SimpleJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Cloning05_Generic
{
    public Cloning05_Generic() => _checkValues = false;
    public Cloning05_Generic(bool checkValues) => _checkValues = checkValues;

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly Cloningped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemBlox2A()
    {
        var orig = new ModelsGeneric.MemBlox2.MyCoupleA
        {
            Item1 = 123,
            Item2 = "abcdefghijklmnopqrstuvwxyz",
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsGeneric.MemBlox2.MyCoupleA;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Cloning entity is null!");
            if (copy is not ModelsGeneric.MemBlox2.MyCoupleA) throw new Exception("Cloning entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Cloning entity != original");
        }
        return 1;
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
        var copy = orig.ShallowCopy() as ModelsGeneric.MemBlox2.MyCoupleB;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Cloning entity is null!");
            if (copy is not ModelsGeneric.MemBlox2.MyCoupleB) throw new Exception("Cloning entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Cloning entity != original");
        }
        return 1;
    }

}
