using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.MemBlox2.SrcGen.UnitTests;

public class VerifyTests
{
    [Fact]
    public async Task RunVerifyChecks()
    {
        await VerifyChecks.Run();
    }
}
