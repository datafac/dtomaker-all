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

public readonly struct PackedString : IEquatable<PackedString>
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

    public bool Equals(PackedString other) => _block == other._block;
    public override bool Equals(object? obj) => obj is PackedString other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(typeof(PackedString), _block.GetHashCode());
    public static bool operator ==(PackedString left, PackedString right) => left.Equals(right);
    public static bool operator !=(PackedString left, PackedString right) => !left.Equals(right);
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

    public async ValueTask<PackedString> Pack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_value is null) return default;

        Span<byte> target = stackalloc byte[PackedSize];
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(_value, target);
        var result = new PackedString(target);

        if (!embedded)
        {
            await blobStore.PutBlob(BlobKey.From(target.ToArray()), BlobData.From(compressed), cancellation); // todo alloc!
        }

        return result;
    }
}

public readonly struct PackedBinary : IEquatable<PackedBinary>
{
    private readonly BlockB064 _block;
    public PackedBinary(ReadOnlySpan<byte> source) => _block.TryRead(source);
    public void CopyTo(Span<byte> target) => _block.WriteTo(target);
    public byte[] ToByteArray() => _block.ToByteArray();
    public string ToBase64String() => _block.ToBase64String();

    private static UnpackedBinary OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        if (valueIsNull) return new UnpackedBinary(null);
        Octets value = Octets.Wrap(data);
        return new UnpackedBinary(value);
    }

    public async ValueTask<UnpackedBinary> Unpack(IBlobStore blobStore, CancellationToken cancellation)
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

    public bool Equals(PackedBinary other) => _block == other._block;
    public override bool Equals(object? obj) => obj is PackedBinary other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(typeof(PackedBinary), _block.GetHashCode());
    public static bool operator ==(PackedBinary left, PackedBinary right) => left.Equals(right);
    public static bool operator !=(PackedBinary left, PackedBinary right) => !left.Equals(right);
}
public readonly struct UnpackedBinary
{
    private const int PackedSize = 64; // bytes
    private readonly Octets? _value;
    public Octets? Value => _value;
    public UnpackedBinary(Octets? value)
    {
        _value = value;
    }

    public async ValueTask<PackedBinary> Pack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_value is null) return default;

        Span<byte> target = stackalloc byte[PackedSize];
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_value.AsMemory(), target);
        var result = new PackedBinary(target);

        if (!embedded)
        {
            await blobStore.PutBlob(BlobKey.From(target.ToArray()), BlobData.From(compressed), cancellation); // todo alloc!
        }

        return result;
    }
}