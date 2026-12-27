using DTOMaker.TestHelpers;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.JsonSystemText.Tests;


public class EntityGeneratorTests
{
    private static readonly string modelSource =
        """
        using System;
        using DataFac.Memory;
        using DTOMaker.Models;
        namespace MyOrg.Models
        {
            [Entity("05f02cbb-ca0c-4835-9f30-f29c3624b10e")]
            public interface IMyDTO : IEntityBase
            {
                [Member(1)] int  Field1 { get; set; }
                [Member(2)] int? Field2 { get; set; }
            }
            [Entity("420415d7-6fa2-4d9e-9400-083156a7d247")]
            public interface IDerived : IMyDTO
            {
                [Member(1)] String  Field11 { get; set; }
                [Member(2)] String? Field12 { get; set; }
            }
        }
        namespace MyOrg.Model2
        {
            [Entity("cbdcc62d-354d-4cac-9ad2-21303c5ed3dc")]
            public interface IMyDTO : IEntityBase
            {
                [Member(1)] IMyDTO  Field31 { get; set; }
                [Member(2)] IMyDTO? Field32 { get; set; }
            }
        }
        namespace MyOrg.Model3
        {
            [Entity("0f546349-48f6-4159-9b9a-9b75b598b248")]
            public interface IMyDTO : IEntityBase
            {
                [Member(1)] Octets  Field41 { get; set; }
                [Member(2)] Octets? Field42 { get; set; }
            }
        }
        """;

    [Fact] public void EntitySrcGen_GeneratedSourcesLength() => new SourceGenerator().GenerateAndCheckLength(modelSource, 6);
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource0() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 0, "MyOrg.Model2.Global.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource1() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 1, "MyOrg.Model2.JsonSystemText.Domain.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource2() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 2, "MyOrg.Models.JsonSystemText.MyDTO.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource3() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 3, "MyOrg.Models.JsonSystemText.Derived.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource4() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 4, "MyOrg.Model2.JsonSystemText.MyDTO.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource5() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 5, "MyOrg.Model3.JsonSystemText.MyDTO.g.cs"));
}
