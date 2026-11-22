using Shouldly;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class DefaultValueTests
    {
        [Fact]
        public void MemoryPack()
        {
            var orig = new Testing.ModelsBasic.MemPack.Simple();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
            orig.Field4.ShouldBeEmpty();
        }

        [Fact]
        public void MsgPack2()
        {
            var orig = new Testing.ModelsBasic.MsgPack2.Simple();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
            orig.Field4.ShouldBeEmpty();
        }

        [Fact]
        public void NetStrux()
        {
            var orig = new Testing.ModelsBasic.NetStrux.Simple();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
            orig.Field4.ShouldBeEmpty();
        }

        [Fact]
        public void MemBlocks()
        {
            var orig = new Testing.ModelsBasic.MemBlocks.Simple();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
            orig.Field4.ShouldBeEmpty();
        }

        [Fact]
        public void JsonST()
        {
            var orig = new Testing.ModelsBasic.JsonSystemText.Simple();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
            orig.Field4.ShouldBeEmpty();
        }

        [Fact]
        public void JsonNS()
        {
            var orig = new Testing.ModelsBasic.JsonNewtonSoft.Simple();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
            orig.Field4.ShouldBeEmpty();
        }
    }
}
