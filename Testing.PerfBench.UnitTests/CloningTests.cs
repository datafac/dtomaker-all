using System.Threading.Tasks;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class CloningTests
    {
        [Fact] public async ValueTask Cloning_Nothing_MemBlocks() => _ = await new Cloning01_Nothing(true).MemBlocks();
        [Fact] public async ValueTask Cloning_Nothing_MemBlox2() => _ = await new Cloning01_Nothing(true).MemBlox2();
        [Fact] public async ValueTask Cloning_Nothing_JsonSystemText() => _ = await new Cloning01_Nothing(true).JsonSystemText();

        [Fact] public async ValueTask Cloning_Simple_MemBlocks() => _ = await new Cloning02_Simple(true).MemBlocks();
        [Fact] public async ValueTask Cloning_Simple_MemBlox2() => _ = await new Cloning02_Simple(true).MemBlox2();
        [Fact] public async ValueTask Cloning_Simple_JsonSystemText() => _ = await new Cloning02_Simple(true).JsonSystemText();

        [Fact] public async ValueTask Cloning_Large_MemBlocks() => _ = await new Cloning03_Large(true).MemBlocks();
        [Fact] public async ValueTask Cloning_Large_MemBlox2() => _ = await new Cloning03_Large(true).MemBlox2();
        [Fact] public async ValueTask Cloning_Large_JsonSystemText() => _ = await new Cloning03_Large(true).JsonSystemText();

        [Fact] public async ValueTask Cloning_Packable_MemBlox2String() => _ = await new Cloning04_Packable(true).MemBlox2String();
        [Fact] public async ValueTask Cloning_Packable_MemBlox2Binary() => _ = await new Cloning04_Packable(true).MemBlox2Binary();
        [Fact] public async ValueTask Cloning_Packable_MemBlox2Entity() => _ = await new Cloning04_Packable(true).MemBlox2Entity();

        [Fact] public async ValueTask Cloning_Generic_MemBlox2A() => _ = await new Cloning05_Generic(true).MemBlox2A();
        [Fact] public async ValueTask Cloning_Generic_MemBlox2B() => _ = await new Cloning05_Generic(true).MemBlox2B();

        [Fact] public async ValueTask Cloning_Shared_MemBlox2A() => _ = await new Cloning09_Shared(true).MemBlox2A();
        [Fact] public async ValueTask Cloning_Shared_MemBlox2B() => _ = await new Cloning09_Shared(true).MemBlox2B();
    }
}
