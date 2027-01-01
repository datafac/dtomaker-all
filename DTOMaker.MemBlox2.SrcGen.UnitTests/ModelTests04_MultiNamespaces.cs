using DTOMaker.TestHelpers;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.MemBlox2.SrcGen.UnitTests;

public class ModelTests04_MultiNamespaces
{
    private static readonly string modelSource =
        """
        using System;
        using DataFac.Memory;
        using DTOMaker.Models;
        namespace MyOrg.Models1
        {
            [Entity("64a396f7-67f5-4c60-b33d-f907cc67b5d5", 0, ClassModifier.Sealed)]
            public interface IMyDTO : IEntityBase
            {
            }
        }
        namespace MyOrg.Models2
        {
            [Entity("f36ceadd-987e-4f36-9dec-e565a28a753f", 0, ClassModifier.Sealed)]
            public interface IMyDTO : IEntityBase
            {
            }
        }
        """;

    [Fact] public void EntitySrcGen_GeneratedSourcesLength() => new SourceGenerator().GenerateAndCheckLength(modelSource, 3);
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource0() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 0, "MemBlox2.Helpers.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource1() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 1, "MyOrg.Models1.MemBlox2.MyDTO.g.cs"));
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource2() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 2, "MyOrg.Models2.MemBlox2.MyDTO.g.cs"));
}
