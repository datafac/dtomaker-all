using DTOMaker.Models;
using DTOMaker.Runtime.JsonSystemText;
using DTOMaker.SrcGen.JsonSystemText.IntTests.JsonSystemText;
using Shouldly;
using System;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.SrcGen.JsonSystemText.IntTests
{
    [Entity("10a92eb2-223c-4b36-a0f3-57d6c5b3f28e")] public interface INode : IEntityBase { [Member(1)] String K { get; set; } }
    [Entity("1d85c1d4-68cf-4143-8ce8-52503699d78a")] public interface IStringNode : INode { [Member(1)] String V { get; set; } }
    [Entity("cea33ab9-cf62-40cf-bbfb-ef163c761ab8")] public interface INumberNode : INode { [Member(1)] Int64 V { get; set; } }
    [Entity("9e53f769-6b56-4a30-aa5f-e8449ab9eab7")] public interface ITree : IEntityBase
    {
        [Member(1)] ITree? L { get; set; }
        [Member(2)] ITree? R { get; set; }
        [Member(3)] INode? N { get; set; }
    }

    public class RecursiveGraphTests
    {
        public string Roundtrip_Graph(Tree orig)
        {
            orig.Freeze();
            var json = orig.SerializeToJson();
            var copy = json.DeserializeFromJson<Tree>();
            copy.ShouldNotBeNull();
            copy.Freeze();
            copy.ShouldBe(orig);
            return json;
        }

        [Fact]
        public async Task Roundtrip_Tree()
        {
            var tree = new Tree
            {
                L = new Tree
                {
                    N = new StringNode
                    {
                        K = "L",
                        V = "LStr"
                    }
                },
                R = new Tree
                {
                    N = new NumberNode
                    {
                        K = "R",
                        V = 314L
                    }
                },
                N = new StringNode
                {
                    K = "M",
                    V = "MStr"
                }
            };
            string json = Roundtrip_Graph(tree);
            await Verifier.Verify(json);
        }
    }
}
