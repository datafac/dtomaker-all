using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("5c03135f-a179-4552-a7d5-7fd3842b736e")]
public interface ISimpleDTO_Guid : IEntityBase
{
    [Member(1)] Guid Field1 { get; set; }
    [Member(2)] Guid? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_Guid
{
    public async Task<string> Roundtrip_GuidAsync(Guid reqValue, Guid? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_Guid { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_Guid(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    private static readonly Guid guidValue = Guid.Parse("12345678-1234-1234-1234-1234567890ab");
    [Fact] public async Task Roundtrip_Guid_Defaults() => await Verifier.Verify(await Roundtrip_GuidAsync(default, null));
    [Fact] public async Task Roundtrip_Guid_UnitVals() => await Verifier.Verify(await Roundtrip_GuidAsync(Guid.Empty, guidValue));

}
