using Shouldly;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public class CloningTests
    {
        [Fact] public async ValueTask Cloning_NothingV2_MemoryPack() => _ = await new Cloning_NothingV2(true).MemoryPack();
        [Fact] public async ValueTask Cloning_NothingV2_MsgPack2() => _ = await new Cloning_NothingV2(true).MsgPack2();
        [Fact] public async ValueTask Cloning_NothingV2_MemBlocks() => _ = await new Cloning_NothingV2(true).MemBlocks();
        [Fact] public async ValueTask Cloning_NothingV2_NetStrux() => _ = await new Cloning_NothingV2(true).NetStrux();
        [Fact] public async ValueTask Cloning_NothingV2_JsonSystemText() => _ = await new Cloning_NothingV2(true).JsonSystemText();
        [Fact] public async ValueTask Cloning_NothingV2_JsonNewtonSoft() => _ = await new Cloning_NothingV2(true).JsonNewtonSoft();

        [Fact] public async ValueTask Cloning_SimpleV2_MemoryPack() => _ = await new Cloning_SimpleV2(true).MemoryPack();
        [Fact] public async ValueTask Cloning_SimpleV2_MsgPack2() => _ = await new Cloning_SimpleV2(true).MsgPack2();
        [Fact] public async ValueTask Cloning_SimpleV2_MemBlocks() => _ = await new Cloning_SimpleV2(true).MemBlocks();
        [Fact] public async ValueTask Cloning_SimpleV2_NetStrux() => _ = await new Cloning_SimpleV2(true).NetStrux();
        [Fact] public async ValueTask Cloning_SimpleV2_JsonSystemText() => _ = await new Cloning_SimpleV2(true).JsonSystemText();
        [Fact] public async ValueTask Cloning_SimpleV2_JsonNewtonSoft() => _ = await new Cloning_SimpleV2(true).JsonNewtonSoft();
    }
}
