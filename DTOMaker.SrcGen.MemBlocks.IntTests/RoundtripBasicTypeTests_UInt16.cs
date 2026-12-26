using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("395de2f1-cc2a-4b43-ba3d-ea648c551ba0")]
public interface ISimpleDTO_UInt16 : IEntityBase
{
    [Member(1)] UInt16 Field1 { get; set; }
    [Member(2)] UInt16? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_UInt16
{
    public async Task<string> Roundtrip_UInt16Async(UInt16 reqValue, UInt16? optValue)
    {
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_UInt16 { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, CancellationToken.None);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_UInt16(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_UInt16_Defaults() => await Verifier.Verify(await Roundtrip_UInt16Async(default, null));
    [Fact] public async Task Roundtrip_UInt16_MaxValue() => await Verifier.Verify(await Roundtrip_UInt16Async(UInt16.MaxValue, UInt16.MaxValue));
    [Fact] public async Task Roundtrip_UInt16_MinValue() => await Verifier.Verify(await Roundtrip_UInt16Async(UInt16.MinValue, UInt16.MinValue));
    [Fact] public async Task Roundtrip_UInt16_UnitVals() => await Verifier.Verify(await Roundtrip_UInt16Async(1, 1));

}
