using DataFac.Memory;
using DataFac.Storage.Testing;
using Shouldly;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.Runtime.Tests
{
    public enum ValueKind
    {
        Null,
        Zero,
        Small,
        Large,
    }

    public class PackableStringTests
    {
        private static string? GetString(ValueKind kind)
        {
            return kind switch
            {
                ValueKind.Null => null,
                ValueKind.Zero => string.Empty,
                ValueKind.Small => "Hello, World!",
                ValueKind.Large => new string(Enumerable.Range(0, 512).Select(c => (char)c).ToArray()),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
            };
        }

        [Theory]
        [InlineData(ValueKind.Null)]
        [InlineData(ValueKind.Zero)]
        [InlineData(ValueKind.Small)]
        [InlineData(ValueKind.Large)]

        public async ValueTask RoundtripValue(ValueKind kind)
        {
            var cancellation = TestContext.Current.CancellationToken;
            TestBlobStore _blobStore = new TestBlobStore();

            var origValue = GetString(kind);

            var step0 = new Packable2String(origValue);
            step0.HasValue.ShouldBeTrue();
            step0.IsPacked.ShouldBeFalse();

            var step1 = await step0.Pack(_blobStore, cancellation);
            step1.HasValue.ShouldBeTrue();
            step1.IsPacked.ShouldBeTrue();

            // simulate deserialization
            var step2 = new Packable2String(step1.Memory);
            step2.HasValue.ShouldBeFalse();
            step2.IsPacked.ShouldBeTrue();

            var step3 = await step2.Unpack(_blobStore, cancellation);
            step3.HasValue.ShouldBeTrue();
            step3.IsPacked.ShouldBeTrue();

            var copyValue = step3.Value;
            copyValue.ShouldBe(origValue);
        }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Verify fails under net481
        /// </summary>
        [Theory]
        [InlineData(ValueKind.Null)]
        [InlineData(ValueKind.Zero)]
        [InlineData(ValueKind.Small)]
        [InlineData(ValueKind.Large)]
        public async ValueTask VerifyPacked(ValueKind kind)
        {
            var cancellation = TestContext.Current.CancellationToken;
            TestBlobStore _blobStore = new TestBlobStore();

            var origValue = GetString(kind);
            var step0 = new Packable2String(origValue);
            var step1 = await step0.Pack(_blobStore, cancellation);

            // verify buffer
            await Verifier.Verify(step1.Memory);
        }
#endif

    }
}