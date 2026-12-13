using System.Threading.Tasks;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class RoundtripTests
    {
        [Fact] public async ValueTask Roundtrip_Nothing_MemoryPack() => _ = await new Roundtrip01_Nothing(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_Nothing_MsgPack2() => _ = await new Roundtrip01_Nothing(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_Nothing_MemBlocks() => _ = await new Roundtrip01_Nothing(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_Nothing_NetStrux() => _ = await new Roundtrip01_Nothing(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_Nothing_JsonSystemText() => _ = await new Roundtrip01_Nothing(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_Nothing_JsonNewtonSoft() => _ = await new Roundtrip01_Nothing(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_Simple_MemoryPack() => _ = await new Roundtrip02_Simple(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_Simple_MsgPack2() => _ = await new Roundtrip02_Simple(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_Simple_MemBlocks() => _ = await new Roundtrip02_Simple(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_Simple_NetStrux() => _ = await new Roundtrip02_Simple(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_Simple_JsonSystemText() => _ = await new Roundtrip02_Simple(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_Simple_JsonNewtonSoft() => _ = await new Roundtrip02_Simple(true).JsonNewtonSoft();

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

        [Fact] public async ValueTask Roundtrip_Large_MemoryPack() => _ = await new Roundtrip06_Large(true).MemoryPack();
        [Fact] public async ValueTask Roundtrip_Large_MsgPack2() => _ = await new Roundtrip06_Large(true).MsgPack2();
        [Fact] public async ValueTask Roundtrip_Large_MemBlocks() => _ = await new Roundtrip06_Large(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_Large_NetStrux() => _ = await new Roundtrip06_Large(true).NetStrux();
        [Fact] public async ValueTask Roundtrip_Large_JsonSystemText() => _ = await new Roundtrip06_Large(true).JsonSystemText();
        [Fact] public async ValueTask Roundtrip_Large_JsonNewtonSoft() => _ = await new Roundtrip06_Large(true).JsonNewtonSoft();

        [Fact] public async ValueTask Roundtrip_PackableEmbedded_PackUnpackString() => _ = await new Roundtrip07_PackableEmbedded(true).PackUnpackString();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_PackUnpackBinary() => _ = await new Roundtrip07_PackableEmbedded(true).PackUnpackBinary();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_MemoryPackString() => _ = await new Roundtrip07_PackableEmbedded(true).MemoryPackString();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_MemoryPackBinary() => _ = await new Roundtrip07_PackableEmbedded(true).MemoryPackBinary();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_NetStruxString() => _ = await new Roundtrip07_PackableEmbedded(true).NetStruxString();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_NetStruxBinary() => _ = await new Roundtrip07_PackableEmbedded(true).NetStruxBinary();

        [Fact] public async ValueTask Roundtrip_PackableExternal_PackUnpackString() => _ = await new Roundtrip08_PackableExternal(true).PackUnpackString();
        [Fact] public async ValueTask Roundtrip_PackableExternal_PackUnpackBinary() => _ = await new Roundtrip08_PackableExternal(true).PackUnpackBinary();
        [Fact] public async ValueTask Roundtrip_PackableExternal_MemoryPackString() => _ = await new Roundtrip08_PackableExternal(true).MemoryPackString();
        [Fact] public async ValueTask Roundtrip_PackableExternal_MemoryPackBinary() => _ = await new Roundtrip08_PackableExternal(true).MemoryPackBinary();
        [Fact] public async ValueTask Roundtrip_PackableExternal_NetStruxString() => _ = await new Roundtrip08_PackableExternal(true).NetStruxString();
        [Fact] public async ValueTask Roundtrip_PackableExternal_NetStruxBinary() => _ = await new Roundtrip08_PackableExternal(true).NetStruxBinary();
    }
}