using System.Threading.Tasks;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class CloningTests
    {
        [Fact] public async ValueTask Cloning_Nothing_MemoryPack() => _ = await new Cloning01_Nothing(true).MemoryPack();
        [Fact] public async ValueTask Cloning_Nothing_MsgPack2() => _ = await new Cloning01_Nothing(true).MsgPack2();
        [Fact] public async ValueTask Cloning_Nothing_MemBlocks() => _ = await new Cloning01_Nothing(true).MemBlocks();
        [Fact] public async ValueTask Cloning_Nothing_NetStrux() => _ = await new Cloning01_Nothing(true).NetStrux();
        [Fact] public async ValueTask Cloning_Nothing_JsonSystemText() => _ = await new Cloning01_Nothing(true).JsonSystemText();
        [Fact] public async ValueTask Cloning_Nothing_JsonNewtonSoft() => _ = await new Cloning01_Nothing(true).JsonNewtonSoft();

        [Fact] public async ValueTask Cloning_Simple_MemoryPack() => _ = await new Cloning02_Simple(true).MemoryPack();
        [Fact] public async ValueTask Cloning_Simple_MsgPack2() => _ = await new Cloning02_Simple(true).MsgPack2();
        [Fact] public async ValueTask Cloning_Simple_MemBlocks() => _ = await new Cloning02_Simple(true).MemBlocks();
        [Fact] public async ValueTask Cloning_Simple_NetStrux() => _ = await new Cloning02_Simple(true).NetStrux();
        [Fact] public async ValueTask Cloning_Simple_JsonSystemText() => _ = await new Cloning02_Simple(true).JsonSystemText();
        [Fact] public async ValueTask Cloning_Simple_JsonNewtonSoft() => _ = await new Cloning02_Simple(true).JsonNewtonSoft();

        [Fact] public async ValueTask Cloning_Large_MemoryPack() => _ = await new Cloning03_Large(true).MemoryPack();
        [Fact] public async ValueTask Cloning_Large_MsgPack2() => _ = await new Cloning03_Large(true).MsgPack2();
        [Fact] public async ValueTask Cloning_Large_MemBlocks() => _ = await new Cloning03_Large(true).MemBlocks();
        [Fact] public async ValueTask Cloning_Large_NetStrux() => _ = await new Cloning03_Large(true).NetStrux();
        [Fact] public async ValueTask Cloning_Large_JsonSystemText() => _ = await new Cloning03_Large(true).JsonSystemText();
        [Fact] public async ValueTask Cloning_Large_JsonNewtonSoft() => _ = await new Cloning03_Large(true).JsonNewtonSoft();

        [Fact] public async ValueTask Cloning_Packable_MemoryPackString() => _ = await new Cloning04_Packable(true).MemoryPackString();
        [Fact] public async ValueTask Cloning_Packable_NetStruxString() => _ = await new Cloning04_Packable(true).NetStruxString();
        [Fact] public async ValueTask Cloning_Packable_MemoryPackBinary() => _ = await new Cloning04_Packable(true).MemoryPackBinary();
        [Fact] public async ValueTask Cloning_Packable_NetStruxBinary() => _ = await new Cloning04_Packable(true).NetStruxBinary();
        [Fact] public async ValueTask Cloning_Packable_MemoryPackEntity() => _ = await new Cloning04_Packable(true).MemoryPackEntity();
        [Fact] public async ValueTask Cloning_Packable_NetStruxEntity() => _ = await new Cloning04_Packable(true).NetStruxEntity();
    }
}
