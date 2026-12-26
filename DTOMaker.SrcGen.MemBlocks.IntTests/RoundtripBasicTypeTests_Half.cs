using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

#if NET7_0_OR_GREATER
[Entity("b08f9fd7-7703-4164-8b30-06f1a8696ed3")]
public interface ISimpleDTO_Half : IEntityBase
{
    [Member(1)] Half Field1 { get; set; }
    [Member(2)] Half? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_Half
{
    public async Task<string> Roundtrip_HalfAsync(Half reqValue, Half? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_Half { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_Half(buffer);
        copy.ShouldNotBeNull();
        if (Half.IsNaN(reqValue))
        {
            Half.IsNaN(copy.Field1).ShouldBeTrue();
        }
        else
        {
            copy.ShouldBe(orig);
            copy.Field1.ShouldBe(reqValue);
        }
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_Half_Defaults() => await Verifier.Verify(await Roundtrip_HalfAsync(default, null));
    [Fact] public async Task Roundtrip_Half_Infinite() => await Verifier.Verify(await Roundtrip_HalfAsync(Half.PositiveInfinity, Half.NegativeInfinity));
    [Fact] public async Task Roundtrip_Half_UnitVals() => await Verifier.Verify(await Roundtrip_HalfAsync(Half.One, Half.NegativeOne));
    [Fact] public async Task Roundtrip_Half_Maximums_Net70() => await Verifier.Verify(await Roundtrip_HalfAsync(Half.MaxValue, Half.MinValue));
    [Fact] public async Task Roundtrip_Half_NaNEpsil_Net70() => await Verifier.Verify(await Roundtrip_HalfAsync(Half.NaN, Half.Epsilon));

}
#endif
