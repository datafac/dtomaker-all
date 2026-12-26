using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("f61a95ba-5207-44ff-8269-57a7c86e2810")]
public interface ISimpleDTO_Decimal : IEntityBase
{
    [Member(1)] Decimal Field1 { get; set; }
    [Member(2)] Decimal? Field2 { get; set; }
}

public class RoundtripBasicTypeTests_Decimal
{
    public async Task<string> Roundtrip_DecimalAsync(Decimal reqValue, Decimal? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_Decimal { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_Decimal(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_Decimal_Defaults() => await Verifier.Verify(await Roundtrip_DecimalAsync(default, null));
    [Fact] public async Task Roundtrip_Decimal_Maximums() => await Verifier.Verify(await Roundtrip_DecimalAsync(Decimal.MaxValue, Decimal.MinValue));
    [Fact] public async Task Roundtrip_Decimal_UnitVals() => await Verifier.Verify(await Roundtrip_DecimalAsync(Decimal.One, Decimal.MinusOne));

}
