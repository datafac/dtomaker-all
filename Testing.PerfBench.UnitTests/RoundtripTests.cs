using System.Threading.Tasks;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class RoundtripTests
    {
        [Fact] public async ValueTask Roundtrip_Nothing_MemBlocks() => _ = await new Roundtrip01_Nothing(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_Nothing_MemBlox2() => _ = await new Roundtrip01_Nothing(true).MemBlox2();
        [Fact] public async ValueTask Roundtrip_Nothing_JsonSystemText() => _ = await new Roundtrip01_Nothing(true).JsonSystemText();

        [Fact] public async ValueTask Roundtrip_Simple_MemBlocks() => _ = await new Roundtrip02_Simple(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_Simple_MemBlox2() => _ = await new Roundtrip02_Simple(true).MemBlox2();
        [Fact] public async ValueTask Roundtrip_Simple_JsonSystemText() => _ = await new Roundtrip02_Simple(true).JsonSystemText();

        [Fact] public async ValueTask Roundtrip_PolyLeaf_MemBlocks() => _ = await new Roundtrip03_PolyLeaf(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_MemBlox2() => _ = await new Roundtrip03_PolyLeaf(true).MemBlox2();
        [Fact] public async ValueTask Roundtrip_PolyLeaf_JsonSystemText() => _ = await new Roundtrip03_PolyLeaf(true).JsonSystemText();

        [Fact] public async ValueTask Roundtrip_PolyBase_MemBlocks() => _ = await new Roundtrip04_PolyBase(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_PolyBase_MemBlox2() => _ = await new Roundtrip04_PolyBase(true).MemBlox2();
        [Fact] public async ValueTask Roundtrip_PolyBase_JsonSystemText() => _ = await new Roundtrip04_PolyBase(true).JsonSystemText();

        [Fact] public async ValueTask Roundtrip_Generic_MemBlox2A() => _ = await new Roundtrip05_Generic(true).MemBlox2A();
        [Fact] public async ValueTask Roundtrip_Generic_MemBlox2B() => _ = await new Roundtrip05_Generic(true).MemBlox2B();

        [Fact] public async ValueTask Roundtrip_Large_MemBlocks() => _ = await new Roundtrip06_Large(true).MemBlocks();
        [Fact] public async ValueTask Roundtrip_Large_MemBlox2() => _ = await new Roundtrip06_Large(true).MemBlox2();
        [Fact] public async ValueTask Roundtrip_Large_JsonSystemText() => _ = await new Roundtrip06_Large(true).JsonSystemText();

        [Fact] public async ValueTask Roundtrip_PackableEmbedded_PackUnpackString() => _ = await new Roundtrip07_PackableEmbedded(true).PackUnpackString();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_PackUnpackBinary() => _ = await new Roundtrip07_PackableEmbedded(true).PackUnpackBinary();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_MemBlox2String() => _ = await new Roundtrip07_PackableEmbedded(true).MemBlox2String();
        [Fact] public async ValueTask Roundtrip_PackableEmbedded_MemBlox2Binary() => _ = await new Roundtrip07_PackableEmbedded(true).MemBlox2Binary();

        [Fact] public async ValueTask Roundtrip_PackableExternal_PackUnpackString() => _ = await new Roundtrip08_PackableExternal(true).PackUnpackString();
        [Fact] public async ValueTask Roundtrip_PackableExternal_PackUnpackBinary() => _ = await new Roundtrip08_PackableExternal(true).PackUnpackBinary();
        [Fact] public async ValueTask Roundtrip_PackableExternal_MemBlox2String() => _ = await new Roundtrip08_PackableExternal(true).MemBlox2String();
        [Fact] public async ValueTask Roundtrip_PackableExternal_MemBlox2Binary() => _ = await new Roundtrip08_PackableExternal(true).MemBlox2Binary();

        [Fact] public async ValueTask Roundtrip_Shared_MemBlox2A() => _ = await new Roundtrip09_Shared(true).MemBlox2A();
        [Fact] public async ValueTask Roundtrip_Shared_MemBlox2B() => _ = await new Roundtrip09_Shared(true).MemBlox2B();
    }
}