using System.Threading.Tasks;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class RoundtripTests
    {
        [Fact] public async ValueTask Roundtrip_NothingV2_MemoryPack() => _ = await new Roundtrip_NothingV2(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_NothingV2_MsgPack2() => _ = await new Roundtrip_NothingV2(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_NothingV2_MemBlocks() => _ = await new Roundtrip_NothingV2(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_NothingV2_NetStrux() => _ = await new Roundtrip_NothingV2(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_NothingV2_JsonSystemText() => _ = await new Roundtrip_NothingV2(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_NothingV2_JsonNewtonSoft() => _ = await new Roundtrip_NothingV2(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_SimpleV2_MemoryPack() => _ = await new Roundtrip_SimpleV2(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_SimpleV2_MsgPack2() => _ = await new Roundtrip_SimpleV2(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_SimpleV2_MemBlocks() => _ = await new Roundtrip_SimpleV2(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_SimpleV2_NetStrux() => _ = await new Roundtrip_SimpleV2(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_SimpleV2_JsonSystemText() => _ = await new Roundtrip_SimpleV2(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_SimpleV2_JsonNewtonSoft() => _ = await new Roundtrip_SimpleV2(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_PolyLeaf_MemoryPack() => _ = await new Roundtrip_PolyLeaf(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_MsgPack2() => _ = await new Roundtrip_PolyLeaf(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_MemBlocks() => _ = await new Roundtrip_PolyLeaf(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_NetStrux() => _ = await new Roundtrip_PolyLeaf(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_JsonSystemText() => _ = await new Roundtrip_PolyLeaf(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_JsonNewtonSoft() => _ = await new Roundtrip_PolyLeaf(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_PolyBase_MemoryPack() => _ = await new Roundtrip_PolyBase(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_PolyBase_MsgPack2() => _ = await new Roundtrip_PolyBase(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_PolyBase_MemBlocks() => _ = await new Roundtrip_PolyBase(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_PolyBase_NetStrux() => _ = await new Roundtrip_PolyBase(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_PolyBase_JsonSystemText() => _ = await new Roundtrip_PolyBase(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_PolyBase_JsonNewtonSoft() => _ = await new Roundtrip_PolyBase(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_Generic_MemoryPack() => _ = await new Roundtrip_Generic(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_Generic_NetStrux() => _ = await new Roundtrip_Generic(true).NetStrux();
    }
}