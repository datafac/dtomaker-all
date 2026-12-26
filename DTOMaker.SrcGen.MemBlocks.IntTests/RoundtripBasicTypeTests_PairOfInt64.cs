using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("953d92c6-b5f2-4430-b53b-ef2756604a6c")]
public interface ISimpleDTO_PairOfInt64 : IEntityBase
{
    [Member(1)] PairOfInt64 Field1 { get; set; }
    [Member(2)] PairOfInt64? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_PairOfInt64
{
    public async Task<string> Roundtrip_PairOfInt64Async(PairOfInt64 reqValue, PairOfInt64? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_PairOfInt64 { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_PairOfInt64(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_PairOfInt64_Defaults() => await Verifier.Verify(await Roundtrip_PairOfInt64Async(default, null));
    [Fact]
    public async Task Roundtrip_PairOfInt64_Maximums()
        => await Verifier.Verify(await Roundtrip_PairOfInt64Async(
            new PairOfInt64(Int64.MaxValue, Int64.MaxValue),
            new PairOfInt64(Int64.MinValue, Int64.MinValue)));
}
