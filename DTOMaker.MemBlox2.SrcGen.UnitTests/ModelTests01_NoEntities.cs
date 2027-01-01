using DTOMaker.TestHelpers;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.MemBlox2.SrcGen.UnitTests;

public class ModelTests01_NoEntities
{
    private static readonly string modelSource =
        """
        using System;
        using DataFac.Memory;
        using DTOMaker.Models;
        namespace MyOrg.Models
        {
        }
        """;

    [Fact] public void EntitySrcGen_GeneratedSourcesLength() => new SourceGenerator().GenerateAndCheckLength(modelSource, 1);
    [Fact] public async Task EntitySrcGen_VerifyGeneratedSource0() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 0, "MemBlox2.Helpers.g.cs"));
}
