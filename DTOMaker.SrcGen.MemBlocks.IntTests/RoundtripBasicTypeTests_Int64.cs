using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("20d1a53b-968e-4e27-a228-7ca4d071e0bf")]
public interface ISimpleDTO_Int64 : IEntityBase
{
    [Member(1)] Int64 Field1 { get; set; }
    [Member(2)] Int64? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_Int64
{
    public async Task<string> Roundtrip_Int64Async(Int64 reqValue, Int64? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_Int64 { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_Int64(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_Int64_Defaults() => await Verifier.Verify(await Roundtrip_Int64Async(default, null));
    [Fact] public async Task Roundtrip_Int64_MaxValue() => await Verifier.Verify(await Roundtrip_Int64Async(Int64.MaxValue, Int64.MaxValue));
    [Fact] public async Task Roundtrip_Int64_MinValue() => await Verifier.Verify(await Roundtrip_Int64Async(Int64.MinValue, Int64.MinValue));
    [Fact] public async Task Roundtrip_Int64_UnitVals() => await Verifier.Verify(await Roundtrip_Int64Async(1, -1));

}