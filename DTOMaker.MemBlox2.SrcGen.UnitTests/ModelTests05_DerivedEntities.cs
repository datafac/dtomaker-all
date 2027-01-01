using DTOMaker.TestHelpers;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.MemBlox2.SrcGen.UnitTests;

public class ModelTests05_DerivedEntities
{
    private static readonly string modelSource =
        """
        using System;
        using DataFac.Memory;
        using DTOMaker.Models;
        namespace MyOrg.Models1
        {
            [Entity("61b7c1e2-c045-4bb3-b1e5-e34619975600", 0, ClassModifier.Abstract)]
            public interface IMyDTO1 : IEntityBase
            {
            }
        }
        namespace MyOrg.Models2
        {
            [Entity("033a9281-3114-46c5-9212-ade35454e142", 0, ClassModifier.Sealed)]
            public interface IMyDTO2 : MyOrg.Models1.IMyDTO1
            {
            }
        }
        """;

    [Fact] public void EntitySrcGen_GeneratedSourcesLength() => new SourceGenerator().GenerateAndCheckLength(modelSource, 3);
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource0() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 0, "MemBlox2.Helpers.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource1() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 1, "MyOrg.Models1.MemBlox2.MyDTO1.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource2() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 2, "MyOrg.Models2.MemBlox2.MyDTO2.g.cs"));
}
