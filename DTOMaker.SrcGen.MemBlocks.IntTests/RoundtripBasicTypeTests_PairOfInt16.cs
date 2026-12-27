using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("e1cfe60d-61c3-4d7b-9888-d9086a66b6e8")]
public interface ISimpleDTO_PairOfInt16 : IEntityBase
{
    [Member(1)] PairOfInt16 Field1 { get; set; }
    [Member(2)] PairOfInt16? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_PairOfInt16
{
#if !NET5_0_OR_GREATER
    private static readonly bool _verifyInitialized = VerifyInitializer.EnsureInitialized();
#endif

    public async Task<string> Roundtrip_PairOfInt16Async(PairOfInt16 reqValue, PairOfInt16? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_PairOfInt16 { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_PairOfInt16(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact]
    public async Task Roundtrip_PairOfInt16_Defaults()
    {
#if !NET5_0_OR_GREATER
        _verifyInitialized.ShouldBeTrue();
#endif

        await Verifier.Verify(await Roundtrip_PairOfInt16Async(default, null));
    }

    [Fact]
    public async Task Roundtrip_PairOfInt16_Maximums()
    {
        await Verifier.Verify(await Roundtrip_PairOfInt16Async(
                new PairOfInt16(Int16.MaxValue, Int16.MaxValue),
                new PairOfInt16(Int16.MinValue, Int16.MinValue)));
    }
}
