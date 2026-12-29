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
    public async ValueTask<long> MemBlox2String()
    {
        var packedString = await new UnpackedString(stringValue).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemBlox2.ExternalString
        {
            StringContent = packedString,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.MemBlox2.ExternalString;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> MemBlox2Binary()
    {
        var packableBinary = await new PackableOctets(binaryValue).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemBlox2.ExternalBinary
        {
            BinaryContent = packableBinary,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.MemBlox2.ExternalBinary;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }

    [Benchmark]
    public async ValueTask<long> MemBlox2Entity()
    {
        var entity = new ModelsPackable.MemBlox2.Simple() { Field1 = 123456L, Field2 = null, Field3 = stringValue };
        entity.Freeze();
        var content = await new PackableEntity<ISimple, ModelsPackable.MemBlox2.Simple>(entity).Pack(_dataStore, CancellationToken.None);
        var orig = new ModelsPackable.MemBlox2.ExternalEntity
        {
            Entity = content,
        };
        orig.Freeze();
        var copy = orig.ShallowCopy() as ModelsPackable.MemBlox2.ExternalEntity;
        if (_checkValues)
        {
            if (copy is null) throw new Exception("Roundtrip entity is null!");
            if (!copy.Equals(orig)) throw new Exception("Roundtrip entity != original");
        }
        return 1;
    }
}
