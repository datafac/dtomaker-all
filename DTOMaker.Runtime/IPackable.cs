using DataFac.Memory;
using DataFac.Storage;
using DataFac.UnsafeHelpers;
using DTOMaker.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DTOMaker.Runtime;

public interface IPackableBase
{
    bool IsPacked { get; }
    ReadOnlyMemory<byte> Memory { get; }
}

public interface IPackable<TPublic> : IPackableBase where TPublic : class
{
    bool HasValue { get; } // todo rename IsUnpacked
    TPublic? Value { get; }

    /// <summary>
    /// Embeds the unpacked value into a 64-byte buffer if it fits. If not, saves the value 
    /// in the given blob store and embeds the immutable content identifier into the buffer.
    /// </summary>
    /// <param name="blobStore">The blob store that receives the packed value or content identifier.</param>
    /// <param name="cancellation">A cancellation token that can cancel the packing operation.</param>
    /// <returns>A task that represents the packing operation.</returns>
    ValueTask<IPackable<TPublic>> Pack(IBlobStore blobStore, CancellationToken cancellation);

    ValueTask<IPackable<TPublic>> Unpack(IBlobStore blobStore, CancellationToken cancellation);
}

public readonly struct PackedString
{
    private readonly BlockB064 _block;
    public PackedString(ReadOnlySpan<byte> source) => _block.TryRead(source);
    public void CopyTo(Span<byte> target) => _block.WriteTo(target);
    public byte[] ToByteArray() => _block.ToByteArray();
    public string ToBase64String() => _block.ToBase64String();

    private static UnpackedString OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        if (valueIsNull) return new UnpackedString(null);
#if NET5_0_OR_GREATER
        string value = System.Text.Encoding.UTF8.GetString(data.Span);
#else
        string value = System.Text.Encoding.UTF8.GetString(data.ToArray()); // required alloc
#endif
        return new UnpackedString(value);
    }

    public async ValueTask<UnpackedString> Unpack(IBlobStore blobStore, CancellationToken cancellation)
    {
        var block = _block;
        ReadOnlySpan<byte> source = BlockHelper.AsReadOnlySpan(ref block);
        (bool embedded, ReadOnlyMemory<byte>? embeddedData) = BlobHelpers.TryGetEmbedded(source);
        if (embedded)
        {
            return embeddedData.HasValue
                ? OnNewUnpacked(false, embeddedData.Value)
                : OnNewUnpacked(true, ReadOnlyMemory<byte>.Empty);
        }
        else
        {
            var (_, _, compAlgo, _, _) = BlobIdV1.ReadNonEmbedded(source);
            BlobData blobData = await blobStore.GetBlob(BlobKey.From(source.ToArray()), cancellation); // todo alloc!
            return blobData.HasValue
                ? OnNewUnpacked(false, BlobHelpers.DecompressData(compAlgo, blobData.Bytes))
                : OnNewUnpacked(true, ReadOnlyMemory<byte>.Empty);
        }
    }

}
public readonly struct UnpackedString
{
    private const int PackedSize = 64; // bytes
    private readonly string? _value;
    public string? Value => _value;
    public UnpackedString(string? value)
    {
        _value = value;
    }

    private static (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(string? value, Span<byte> target)
    {
        if (value is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(value, target);
        return (false, embedded, compressed);
    }

    public async ValueTask<PackedString> Pack(IBlobStore blobStore, CancellationToken cancellation)
    {
        Span<byte> target = stackalloc byte[PackedSize];
        (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) = OnCompressValue(_value, target);
        var result = new PackedString(target);

        if (!isNull && !embedded)
        {
            await blobStore.PutBlob(BlobKey.From(target.ToArray()), BlobData.From(compressed), cancellation); // todo alloc!
        }

        return result;
    }
}