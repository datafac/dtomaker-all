using DataFac.Memory;
using DataFac.Storage.Testing;
using Shouldly;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VerifyXunit;
using Xunit;

namespace DTOMaker.Runtime.Tests;

public enum ValueKind
{
    Null,
    Zero,
    Small,
    Large,
}

public class PackableBinaryTests
{
    private static Octets? GetOctets(ValueKind kind)
    {
        return kind switch
        {
            ValueKind.Null => null,
            ValueKind.Zero => Octets.Empty,
            ValueKind.Small => new Octets(Encoding.UTF8.GetBytes("Hello, World!")),
            ValueKind.Large => new Octets(Encoding.UTF8.GetBytes(new string(Enumerable.Range(0, 512).Select(c => (char)c).ToArray()))),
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

        Octets? origValue = GetOctets(kind);
        UnpackedBinary step0 = new UnpackedBinary(origValue);
        PackedBinary step1 = await step0.Pack(_blobStore, cancellation);

        // simulate transport
        Span<byte> buffer = stackalloc byte[64];
        step1.CopyTo(buffer);

        // simulate deserialization
        PackedBinary step2 = new PackedBinary(buffer);

        UnpackedBinary step3 = await step2.Unpack(_blobStore, cancellation);

        Octets? copyValue = step3.Value;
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

        var origValue = GetOctets(kind);
        var step0 = new UnpackedBinary(origValue);
        var step1 = await step0.Pack(_blobStore, cancellation);

        // verify buffer
        await Verifier.Verify(step1.ToBase64String());
    }
#endif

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

        string? origValue = GetString(kind);
        UnpackedString step0 = new UnpackedString(origValue);
        PackedString step1 = await step0.Pack(_blobStore, cancellation);

        // simulate transport
        Span<byte> buffer = stackalloc byte[64];
        step1.CopyTo(buffer);

        // simulate deserialization
        PackedString step2 = new PackedString(buffer);

        UnpackedString step3 = await step2.Unpack(_blobStore, cancellation);

        string? copyValue = step3.Value;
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
        var step0 = new UnpackedString(origValue);
        var step1 = await step0.Pack(_blobStore, cancellation);

        // verify buffer
        await Verifier.Verify(step1.ToBase64String());
    }
#endif

}