using DTOMaker.Models;
using DTOMaker.SrcGen.MemBlocks.IntTests.MemBlocks;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.IntTests;

[Entity("29bfc321-78ab-440e-9de7-4d1ceff4c46e")]
public interface ISimpleDTO_DayOfWeek : IEntityBase
{
    [Member(1, NativeType.Byte, typeof(DTOMaker.Models.DayOfWeekConverter))] DayOfWeek Field1 { get; }
    [Member(2, NativeType.Byte, typeof(DTOMaker.Models.DayOfWeekConverter))] DayOfWeek? Field2 { get; }
}

public class RoundtripBasicTypeTests_Custom_DayOfWeek
{
    public async Task<string> Roundtrip_DayOfWeekAsync(DayOfWeek reqValue, DayOfWeek? optValue)
    {
        var cancellation = TestContext.Current.CancellationToken;
        using var blobStore = new DataFac.Storage.Testing.TestBlobStore();
        var orig = new SimpleDTO_DayOfWeek { Field1 = reqValue, Field2 = optValue };
        await orig.Pack(blobStore, cancellation);
        orig.Field1.ShouldBe(reqValue);
        orig.Field2.ShouldBe(optValue);
        var buffer = orig.Serialize();
        var copy = new SimpleDTO_DayOfWeek(buffer);
        copy.ShouldNotBeNull();
        copy.ShouldBe(orig);
        copy.Equals(orig).ShouldBeTrue();
        copy.Field1.ShouldBe(reqValue);
        copy.Field2.ShouldBe(optValue);
        return buffer.ToDisplay();
    }

    [Fact] public async Task Roundtrip_DayOfWeek_Defaults() => await Verifier.Verify(await Roundtrip_DayOfWeekAsync(default, null));
    [Fact] public async Task Roundtrip_DayOfWeek_OneValue() => await Verifier.Verify(await Roundtrip_DayOfWeekAsync(DayOfWeek.Monday, DayOfWeek.Tuesday));
    [Fact] public async Task Roundtrip_DayOfWeek_MaxValue() => await Verifier.Verify(await Roundtrip_DayOfWeekAsync(DayOfWeek.Saturday, DayOfWeek.Sunday));

}
