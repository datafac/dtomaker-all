using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

#if NET7_0_OR_GREATER
[Entity("da3a6779-a040-4680-8e93-c7fac5a0a15b")]
public interface ISimpleDTO_UInt128 : IEntityBase
{
    [Member(1)] UInt128 Field1 { get; set; }
    [Member(2)] UInt128? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_UInt128
{
    public async Task<string> Roundtrip_UInt128Async(UInt128 reqValue, UInt128? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_UInt128 { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_UInt128(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_UInt128_Defaults() => await Verifier.Verify(await Roundtrip_UInt128Async(default, null));
    [Fact] public async Task Roundtrip_UInt128_Maximums() => await Verifier.Verify(await Roundtrip_UInt128Async(UInt128.MaxValue, UInt128.MinValue));
    [Fact] public async Task Roundtrip_UInt128_UnitVals() => await Verifier.Verify(await Roundtrip_UInt128Async(UInt128.One, null));
    [Fact] public async Task Roundtrip_UInt128_ZeroVals() => await Verifier.Verify(await Roundtrip_UInt128Async(UInt128.Zero, UInt128.Zero));

}
#endif
