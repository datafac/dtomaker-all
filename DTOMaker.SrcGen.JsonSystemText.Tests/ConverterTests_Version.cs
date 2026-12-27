using DTOMaker.TestHelpers;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.JsonSystemText.Tests;

public class ConverterTests_Version
{
    private static readonly string modelSource =
        """
        using System;
        using DataFac.Memory;
        using DTOMaker.Models;
        namespace MyOrg.Models
        {
            [Entity("062462e9-11ac-4603-b4e0-5a96fdbfaca6")]
            public interface IMyDTO : IEntityBase
            {
                [Member(1, NativeType.String, typeof(DTOMaker.Models.VersionConverter))] Version Field1 { get; set; }
            }
        }
        """;

    [Fact] public void CustomSrcGen_GeneratedSourcesLength() => new SourceGenerator().GenerateAndCheckLength(modelSource, 3);
    [Fact] public async Task CustomSrcGen_VerifyGeneratedSource0() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 0, "MyOrg.Models.Global.g.cs"));
    [Fact] public async Task CustomSrcGen_VerifyGeneratedSource1() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 1, "MyOrg.Models.JsonSystemText.Domain.g.cs"));
    [Fact] public async Task CustomSrcGen_VerifyGeneratedSource2() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 2, "MyOrg.Models.JsonSystemText.MyDTO.g.cs"));
}

