using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("10db9401-d56f-4d45-8fc8-8ca060ab2281")]
public interface ISimpleDTO_Bool : IEntityBase
{
    [Member(1)] bool Field1 { get; set; }
    [Member(2)] bool? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_Bool
{

    public async Task<string> Roundtrip_BoolAsync(bool reqValue, bool? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
		var orig = new SimpleDTO_Bool { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_Bool(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Equals(orig).ShouldBeTrue();
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_Bool_Defaults() => await Verifier.Verify(await Roundtrip_BoolAsync(default, null));
    [Fact] public async Task Roundtrip_Bool_MaxValue() => await Verifier.Verify(await Roundtrip_BoolAsync(true, true));
    [Fact] public async Task Roundtrip_Bool_MinValue() => await Verifier.Verify(await Roundtrip_BoolAsync(false, false));

}
