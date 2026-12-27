using DTOMaker.TestHelpers;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.Tests
{
    public class EntityGeneratorTests
    {
        private static readonly string modelSource =
            """
            using System;
            using DataFac.Memory;
            using DTOMaker.Models;
            namespace MyOrg.Models
            {
                [Entity("e67af99a-09aa-4919-badb-905457e7db46")]
                public interface IMyDTO : IEntityBase
                {
                    [Member(1)] long Field1 { get; set; }
                    [Member(2)] int? Field2 { get; set; }
                }
                [Entity("bee5eb3b-5f3f-416e-a8b9-6f90b11bad93")]
                public interface IDerived : IMyDTO
                {
                    [Member(1)] String  Field11 { get; set; }
                    [Member(2)] String? Field12 { get; set; }
                }
            }
            namespace MyOrg.Model2
            {
                [Entity("21a80cc4-b6a1-4a46-9020-9b432c18906b")]
                public interface IMyDTO : IEntityBase
                {
                    [Member(1)] IMyDTO  Field31 { get; set; }
                    [Member(2)] IMyDTO? Field32 { get; set; }
                }
            }
            namespace MyOrg.Model3
            {
                [Entity("17161bee-7d4e-4a18-a4eb-5213c69aaabf")]
                public interface IMyDTO : IEntityBase
                {
                    [Member(1)] Octets  Field41 { get; set; }
                    [Member(2)] Octets? Field42 { get; set; }
                }
            }
            """;

        [Fact] public void EntitySrcGen_GeneratedSourcesLength() => new SourceGenerator().GenerateAndCheckLength(modelSource, 6);
        [Fact] public async Task EntitySrcGen_VerifyGeneratedSource0() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 0, "MyOrg.Model2.Global.g.cs"));
        [Fact] public async Task EntitySrcGen_VerifyGeneratedSource1() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 1, "MyOrg.Model2.MemBlocks.Domain.g.cs"));
        [Fact] public async Task EntitySrcGen_VerifyGeneratedSource2() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 2, "MyOrg.Models.MemBlocks.MyDTO.g.cs"));
        [Fact] public async Task EntitySrcGen_VerifyGeneratedSource3() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 3, "MyOrg.Models.MemBlocks.Derived.g.cs"));
        [Fact] public async Task EntitySrcGen_VerifyGeneratedSource4() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 4, "MyOrg.Model2.MemBlocks.MyDTO.g.cs"));
        [Fact] public async Task EntitySrcGen_VerifyGeneratedSource5() => await Verifier.Verify(new SourceGenerator().GenerateAndGetOutput(modelSource, 5, "MyOrg.Model3.MemBlocks.MyDTO.g.cs"));
    }
}
