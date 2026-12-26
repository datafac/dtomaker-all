using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("4d632c68-389f-496c-829b-e48a56c57d07")]
public interface ISimpleDTO_Char : IEntityBase
{
    [Member(1)] Char Field1 { get; set; }
    [Member(2)] Char? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_Char
{
    public async Task<string> Roundtrip_CharAsync(Char reqValue, Char? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_Char { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_Char(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Equals(orig).ShouldBeTrue();
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_Char_Defaults() => await Verifier.Verify(await Roundtrip_CharAsync(default, null));
    [Fact] public async Task Roundtrip_Char_Value001() => await Verifier.Verify(await Roundtrip_CharAsync(Char.MinValue, Char.MaxValue));
    [Fact] public async Task Roundtrip_Char_Value002() => await Verifier.Verify(await Roundtrip_CharAsync('A', 'z'));

}
