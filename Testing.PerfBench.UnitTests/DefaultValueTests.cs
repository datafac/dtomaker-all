using Shouldly;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class DefaultValueTests
    {
        [Fact]
        public void MemoryPack()
        {
            var orig = new Testing.ModelsBasic.MemPack.SimpleV2();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
        }

        [Fact]
        public void MsgPack2()
        {
            var orig = new Testing.ModelsBasic.MsgPack2.SimpleV2();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
        }

        [Fact]
        public void NetStrux()
        {
            var orig = new Testing.ModelsBasic.NetStrux.SimpleV2();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
        }

        [Fact]
        public void MemBlocks()
        {
            var orig = new Testing.ModelsBasic.MemBlocks.SimpleV2();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
        }

        [Fact]
        public void JsonST()
        {
            var orig = new Testing.ModelsBasic.JsonSystemText.SimpleV2();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
        }

        [Fact]
        public void JsonNS()
        {
            var orig = new Testing.ModelsBasic.JsonNewtonSoft.SimpleV2();
            orig.Field1.ShouldBe(0L);
            orig.Field2.ShouldBeNull();
            orig.Field3.ShouldBeNull();
        }
    }
}
