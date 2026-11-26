using System.Threading.Tasks;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class RoundtripTests
    {
        [Fact] public async ValueTask Roundtrip_NothingV2_MemoryPack() => _ = await new Roundtrip01_Nothing(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_NothingV2_MsgPack2() => _ = await new Roundtrip01_Nothing(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_NothingV2_MemBlocks() => _ = await new Roundtrip01_Nothing(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_NothingV2_NetStrux() => _ = await new Roundtrip01_Nothing(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_NothingV2_JsonSystemText() => _ = await new Roundtrip01_Nothing(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_NothingV2_JsonNewtonSoft() => _ = await new Roundtrip01_Nothing(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_SimpleV2_MemoryPack() => _ = await new Roundtrip02_Simple(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_SimpleV2_MsgPack2() => _ = await new Roundtrip02_Simple(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_SimpleV2_MemBlocks() => _ = await new Roundtrip02_Simple(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_SimpleV2_NetStrux() => _ = await new Roundtrip02_Simple(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_SimpleV2_JsonSystemText() => _ = await new Roundtrip02_Simple(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_SimpleV2_JsonNewtonSoft() => _ = await new Roundtrip02_Simple(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_PolyLeaf_MemoryPack() => _ = await new Roundtrip03_PolyLeaf(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_MsgPack2() => _ = await new Roundtrip03_PolyLeaf(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_MemBlocks() => _ = await new Roundtrip03_PolyLeaf(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_NetStrux() => _ = await new Roundtrip03_PolyLeaf(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_JsonSystemText() => _ = await new Roundtrip03_PolyLeaf(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_JsonNewtonSoft() => _ = await new Roundtrip03_PolyLeaf(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_PolyBase_MemoryPack() => _ = await new Roundtrip04_PolyBase(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_PolyBase_MsgPack2() => _ = await new Roundtrip04_PolyBase(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_PolyBase_MemBlocks() => _ = await new Roundtrip04_PolyBase(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_PolyBase_NetStrux() => _ = await new Roundtrip04_PolyBase(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_PolyBase_JsonSystemText() => _ = await new Roundtrip04_PolyBase(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_PolyBase_JsonNewtonSoft() => _ = await new Roundtrip04_PolyBase(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_Generic_MemoryPack() => _ = await new Roundtrip05_Generic(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_Generic_NetStrux() => _ = await new Roundtrip05_Generic(true).NetStrux();
    }
}