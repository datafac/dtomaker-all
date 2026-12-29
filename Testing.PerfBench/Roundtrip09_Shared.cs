using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using DataFac.Storage.Testing;
using DTOMaker.Runtime;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Testing.PerfBench;

//[SimpleJob(RuntimeMoniker.Net80)]
//[SimpleJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Roundtrip09_Shared
{
    public Roundtrip09_Shared() => _checkValues = false;
    public Roundtrip09_Shared(bool checkValues)
    {
        _checkValues = checkValues;
    }

    /// <summary>
    /// Unit tests should set this to true to validate that the values are correctly roundtripped.
    /// </summary>
    private readonly bool _checkValues;

    private readonly TestBlobStore _dataStore = new TestBlobStore();

    [Benchmark(Baseline = true)]
    public async ValueTask<long> MemBlox2A()
    {
        var origVar = new Testing.ModelsSharedA.MemBlox2.VarBool() { Value = true };
        var origValue = await new PackableEntity<Testing.ModelsSharedA.IVariant, Testing.ModelsSharedA.MemBlox2.Variant>(origVar).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsSharedB.MemBlox2.NamedValue
        {
            Name = "key1",
            Value = origValue
        };
        orig.Freeze();
        var buffer = orig.Serialize();
        int bufferLength = buffer.Length;
        var copy = ModelsSharedB.MemBlox2.NamedValue.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsSharedB.MemBlox2.NamedValue) throw new Exception("Roundtrip entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            if (copy.Name != "key1") throw new Exception("Roundtrip entity.name has incorrect value!");
            var copyValue = await copy.Value.Unpack(_dataStore, CancellationToken.None);
            if (copyValue.Value is not Testing.ModelsSharedA.MemBlox2.VarBool boolValue) throw new Exception("Roundtrip entity.value is not correct type!");
            if (!boolValue.Value) throw new Exception("Roundtrip entity.value has incorrect value!");
        }
        return bufferLength;
    }

    [Benchmark]
    public async ValueTask<long> MemBlox2B()
    {
        var origVar = new Testing.ModelsSharedB.MemBlox2.VarSInt64() { Value = 123456L };
        var origValue = await new PackableEntity<Testing.ModelsSharedA.IVariant, Testing.ModelsSharedA.MemBlox2.Variant>(origVar).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsSharedB.MemBlox2.NamedValue
        {
            Name = "key1",
            Value = origValue
        };
        orig.Freeze();
        var buffer = orig.Serialize();
        int bufferLength = buffer.Length;
        var copy = ModelsSharedB.MemBlox2.NamedValue.DeserializeFrom(buffer.Span);
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (copy is not ModelsSharedB.MemBlox2.NamedValue) throw new Exception("Roundtrip entity is not correct type!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
            if (copy.Name != "key1") throw new Exception("Roundtrip entity.name has incorrect value!");
            var copyValue = await copy.Value.Unpack(_dataStore, CancellationToken.None);
            if (copyValue.Value is not Testing.ModelsSharedB.MemBlox2.VarSInt64 longValue) throw new Exception("Roundtrip entity.value is not correct type!");
            if (longValue.Value != 123456L) throw new Exception("Roundtrip entity.value has incorrect value!");
        }
        return bufferLength;
    }

    // todo? JsonST

}
