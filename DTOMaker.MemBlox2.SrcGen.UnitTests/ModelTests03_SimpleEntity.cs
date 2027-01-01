using DTOMaker.TestHelpers;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.MemBlox2.SrcGen.UnitTests;

public class ModelTests03_SimpleEntity
{
    private static readonly string modelSource =
        """
        using System;
        using DataFac.Memory;
        using DTOMaker.Models;
        namespace MyOrg.Models
        {
            [Entity("95a03c1e-bdab-44a5-80e6-92be4bb4889f", 16)]
            public interface IMyDTO : IEntityBase
            {
                [Member(1)] long Field1 { get; set; }
                [Member(2)] int? Field2 { get; set; }
            }
        }
        """;

    [Fact] public void EntitySrcGen_GeneratedSourcesLength() => new SourceGenerator().GenerateAndCheckLength(modelSource, 3);
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource0() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 0, "MyOrg.Models.Global.g.cs")); // GeneratedNamespace
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource1() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 1, "MyOrg.Models.MemBlox2.Domain.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource2() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 2, "MyOrg.Models.MemBlox2.MyDTO.g.cs"));
    //[Fact] public async Task EntitySrcGen_VerifyGeneratedSource3() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 3, "MyOrg.Models.MemBlocks.Derived.g.cs"));
    //[Fact] public async Task EntitySrcGen_VerifyGeneratedSource4() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 4, "MyOrg.Model2.MemBlocks.MyDTO.g.cs"));
    //[Fact] public async Task EntitySrcGen_VerifyGeneratedSource5() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 5, "MyOrg.Model3.MemBlocks.MyDTO.g.cs"));
}
