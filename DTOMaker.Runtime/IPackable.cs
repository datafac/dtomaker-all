using DataFac.Compression;
using DataFac.Hashing;
using DataFac.Memory;
using DataFac.Storage;
using DTOMaker.Models;
using System;
using System.Buffers.Binary;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DTOMaker.Runtime;

public static class BlobIdV1
{
    public const int Size = 64;
    public const int MaxEmbeddedSize = Size - 2; // 62 bytes for embedded data, 2 bytes for marker and length

    public const int HashOffset = 32;
    public const int HashLength = 32;

    // map
    //  offset  path        len fieldname
    //  00      A.A.A.A.A.A  1  Marker00 '|' for non-embedded or compAlgo char code if embedded
    //  01      A.A.A.A.A.B  1  Marker01 '_' for non-embedded or data length if embedded
    //  02      A.A.A.A.B.A  1  MajorVer
    //  03      A.A.A.A.B.B  1  MinorVer
    //  04      A.A.A.B.A.A  1  CompAlgo
    //  05      A.A.A.B.A.B  1  HashAlgo
    //  06-07   A.A.A.B.B    2  -unused-
    //  08-0B   A.A.B.A      4  BlobSize
    //  0C-0F   A.A.B.B      4  -unused-
    //  10-1F   A.B         16  -unused-
    //  20-3F   B           32  HashData

    //---------- static methods ------------------------------------------------------------

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowBufferWrongSize(string paramName, int requiredSize)
    {
        throw new ArgumentException($"Length must be {requiredSize} bytes", paramName);
    }

    public static void WriteEmbedded(Span<byte> target, BlobCompAlgo compAlgo, ReadOnlyMemory<byte> data)
    {
        if (target.Length != Size) ThrowBufferWrongSize(nameof(target), Size);
        if (data.Length > MaxEmbeddedSize) throw new ArgumentException("Length must be <= 62", nameof(data));
        target.Clear();
        target[0] = compAlgo.ToCharCode();
        target[1] = (byte)(data.Length + (byte)'A');
        data.Span.CopyTo(target.Slice(2));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteHeadPart(Span<byte> target, int blobSize, BlobCompAlgo compAlgo, BlobHashAlgo hashAlgo)
    {
        target[0] = (byte)'|';   // Marker00
        target[1] = (byte)'_';   // Marker01
        target[2] = (byte)1;
        target[3] = (byte)0;
        target[4] = (byte)compAlgo;
        target[5] = (byte)hashAlgo;
        BinaryPrimitives.WriteInt32LittleEndian(target.Slice(8, 4), blobSize);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteSansHash(Span<byte> target, int blobSize, BlobCompAlgo compAlgo, BlobHashAlgo hashAlgo)
    {
        if (target.Length != Size) ThrowBufferWrongSize(nameof(target), Size);
        var header = target.Slice(0, 32); // header is the first 32 bytes, hash data is the last 32 bytes
        header.Clear();
        WriteHeadPart(header, blobSize, compAlgo, hashAlgo);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsDefaultSpan(ReadOnlySpan<byte> byteSpan)
    {
        ReadOnlySpan<long> longSpan = MemoryMarshal.Cast<byte, long>(byteSpan);
        int byteIndex = 0;
        // compare 8 bytes at a time for better performance
        for (int longIndex = 0; longIndex < longSpan.Length; longIndex++)
        {
            if (longSpan[longIndex] != 0) return false;
            byteIndex += sizeof(long);
        }
        // compare remaining bytes
        for (; byteIndex < byteSpan.Length; byteIndex++)
        {
            if (byteSpan[byteIndex] != 0) return false;
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (bool embedded, ReadOnlyMemory<byte>? data) TryReadEmbedded(ReadOnlyMemory<byte> source)
    {
        if (source.Length != Size) ThrowBufferWrongSize(nameof(source), Size);
        var sourceSpan = source.Span;
        if (IsDefaultSpan(sourceSpan)) return (true, null);
        if ((sourceSpan[0] == (byte)'|') && sourceSpan[1] == (byte)'_') return (false, null); // non-embedded format

        var compAlgo = sourceSpan[0].ToCompAlgo();
        int embeddedSize = sourceSpan[1] - (byte)'A';
        return compAlgo switch
        {
            BlobCompAlgo.UnComp => (true, source.Slice(2, embeddedSize)),
            BlobCompAlgo.Snappy => (true, SnappyCompressor.Decompress(source.Slice(2, embeddedSize).Span)),
            _ => (false, null),
        };
    }

    public static (byte majorVer, byte minorVer, BlobCompAlgo compAlgo, BlobHashAlgo hashAlgo, int uncompressedSize) ReadNonEmbedded(ReadOnlySpan<byte> source)
    {
        if (source.Length != Size) ThrowBufferWrongSize(nameof(source), Size);
        // ignore empty and embedded formats
        if (IsDefaultSpan(source)) return (default, default, default, default, 0);
        if ((source[0] != (byte)'|') || source[1] != (byte)'_') return (default, default, default, default, 0);

        // non-embedded format
        int blobSize = BinaryPrimitives.ReadInt32LittleEndian(source.Slice(8, 4));
        return (
            source[2],  // major version
            source[3],  // minor version
            (BlobCompAlgo)source[4],
            (BlobHashAlgo)source[5],
            blobSize);
    }

    public static string ToDisplayString(ReadOnlySpan<byte> source)
    {
        if (source.Length != Size) return $"{nameof(source)} is not a valid V1 BlobId - length must be {Size} bytes.";
        if (IsDefaultSpan(source)) return string.Empty;
        StringBuilder result = new StringBuilder();
        byte marker00 = source[0];
        byte marker01 = source[1];
        if ((marker00 != 0) && marker00 != (byte)'|')
        {
            char marker = (char)marker00;
            int dataSize = marker01 - (byte)'A';
            result.Append(marker);
            result.Append(':');
            result.Append(dataSize);
            result.Append(':');
            result.Append(Convert.ToBase64String(source.Slice(2, dataSize).ToArray()));
            return result.ToString();
        }

        byte majorVer = source[2];
        byte minorVer = source[3];
        var compAlgo = (BlobCompAlgo)source[4];
        var hashAlgo = (BlobHashAlgo)source[5];
        int blobSize = BinaryPrimitives.ReadInt32LittleEndian(source.Slice(8, 4));
        result.Append($"V{majorVer}.{minorVer}:");
        result.Append(blobSize);
        result.Append(':');
        result.Append((char)compAlgo.ToCharCode());
        result.Append(':');
        result.Append((char)hashAlgo.ToCharCode());
        result.Append(':');
        if (hashAlgo != BlobHashAlgo.None)
        {
            result.Append(Convert.ToBase64String(source.Slice(32, 32).ToArray()));
        }
        return result.ToString();
    }
}

public static class BlobHelpers
{
    public static (bool embedded, ReadOnlyMemory<byte> compressedData) CompressData(ReadOnlyMemory<byte> uncompressed, Span<byte> idSpan)
    {
        // Snappier compression and hashing
        var compressResult = SnappyCompressor.CompressData(uncompressed, idSpan.Slice(32, 32), BlobIdV1.MaxEmbeddedSize);

        // embed compressed if small engough
        if (compressResult.Output.Length <= BlobIdV1.MaxEmbeddedSize)
        {
            BlobIdV1.WriteEmbedded(idSpan, compressResult.CompAlgo, compressResult.Output);
            return (true, ReadOnlyMemory<byte>.Empty);
        }
        else
        {
            BlobIdV1.WriteSansHash(idSpan, compressResult.InputSize, compressResult.CompAlgo, BlobHashAlgo.Sha256);
            return (false, compressResult.Output);
        }
    }

    public static (bool embedded, ReadOnlyMemory<byte> compressedData) CompressText(string text, Span<byte> idSpan)
    {
        // Snappier compression and hashing
        var compressResult = SnappyCompressor.CompressText(text, idSpan.Slice(32, 32), BlobIdV1.MaxEmbeddedSize);

        // embed compressed if small engough
        if (compressResult.Output.Length <= BlobIdV1.MaxEmbeddedSize)
        {
            BlobIdV1.WriteEmbedded(idSpan, compressResult.CompAlgo, compressResult.Output);
            return (true, ReadOnlyMemory<byte>.Empty);
        }
        else
        {
            BlobIdV1.WriteSansHash(idSpan, compressResult.InputSize, compressResult.CompAlgo, BlobHashAlgo.Sha256);
            return (false, compressResult.Output);
        }
    }

    public static (bool embedded, ReadOnlyMemory<byte>? decompressed) TryGetEmbedded(ReadOnlyMemory<byte> blobId)
    {
        return BlobIdV1.TryReadEmbedded(blobId);
    }

    public static ReadOnlyMemory<byte> DecompressData(ReadOnlySpan<byte> idSpan, ReadOnlyMemory<byte> blobData)
    {
        var (_, _, compAlgo, _, _) = BlobIdV1.ReadNonEmbedded(idSpan);
        switch (compAlgo)
        {
            case BlobCompAlgo.UnComp:
                return blobData;
            case BlobCompAlgo.Snappy:
                return SnappyCompressor.Decompress(blobData.Span);
            default:
                throw new NotSupportedException($"Compression algorithm {compAlgo} not supported.");
        }
    }
}

public readonly struct Packableqqq<T> : IEquatable<Packableqqq<T>>
    where T : class, IEquatable<T>
{
    // todo? private readonly BlockB064 _block;
    private readonly ReadOnlyMemory<byte> _memory;
    private readonly T? _value;

    private readonly bool _isPacked;
    private readonly bool _hasValue;

    public T? Value => _value;
    public bool IsPacked => _isPacked;
    public bool HasValue => _hasValue;
    public ReadOnlyMemory<byte> Memory => _memory;

    private Packableqqq(bool hasValue, bool isPacked, T? value, ReadOnlyMemory<byte> source)
    {
        _hasValue = hasValue;
        _isPacked = isPacked;
        _value = value;
        _memory = source;
    }

    /// <summary>
    /// Initializes a new instance with the specified value.
    /// </summary>
    /// <param name="value">The value to store.</param>
    public Packableqqq(T? value) : this(true, false, value, ReadOnlyMemory<byte>.Empty) { }
    public Packableqqq(ReadOnlyMemory<byte> source) : this(false, true, null, source) { }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowCannotPackException()
    {
        throw new InvalidOperationException("Cannot pack before value is set.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowCannotUnpackException()
    {
        throw new InvalidOperationException("Cannot unpack without packed data.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowUnsupportedTypeException()
    {
        throw new NotSupportedException($"Unsupported type: Packableqqq<{typeof(T).Name}>");
    }

    /// <summary>
    /// Prepares the field for serialization, which includes generating an immutable content
    /// identifier, and compressing and storing the value in the data store.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async ValueTask<Packableqqq<T>> Pack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_isPacked) return this;
        if (!_hasValue) ThrowCannotPackException();
        if (typeof(T) == typeof(string))
        {
            // pack string text
            string? text = _value as string;
            Memory<byte> target = new byte[64];
            if (text is null)
            {
                target.Span.Clear();
            }
            else
            {
                (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(text, target.Span);
                if (!embedded)
                {
                    await blobStore.PutBlob(BlobKey.From(target), BlobData.From(compressed), cancellation);
                }
            }
            return new Packableqqq<T>(true, true, _value, target);
        }

        if (typeof(T) == typeof(Octets))
        {
            // pack binary data
            Octets? data = _value as Octets;
            Memory<byte> target = new byte[64];
            if (data is null)
            {
                target.Span.Clear();
            }
            else
            {
                (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(data.AsMemory(), target.Span);
                if (!embedded)
                {
                    await blobStore.PutBlob(BlobKey.From(target), BlobData.From(compressed), cancellation);
                }
            }
            return new Packableqqq<T>(true, true, _value, target);
        }

        // todo entities
        ThrowUnsupportedTypeException();
        return default; // unreachable
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static async ValueTask<ReadOnlyMemory<byte>?> UnpackData(ReadOnlyMemory<byte> fieldMemory, IBlobStore blobStore, CancellationToken cancellation)
    {
        (bool embedded, ReadOnlyMemory<byte>? embeddedData) = BlobHelpers.TryGetEmbedded(fieldMemory);
        if (embedded) return embeddedData;

        BlobData data = await blobStore.GetBlob(BlobKey.From(fieldMemory), cancellation);
        return data.HasValue
            ? BlobHelpers.DecompressData(fieldMemory.Span, data.Bytes)
            : (ReadOnlyMemory<byte>?)null;
    }

    public async ValueTask<Packableqqq<T>> Unpack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if(_hasValue) return this;
        if (!_isPacked) ThrowCannotUnpackException();
        if (typeof(T) == typeof(string))
        {
            // unpack string text
            var data = await UnpackData(_memory, blobStore, cancellation);
#if NET8_0_OR_GREATER
            string? text = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.Span) : null;
#else
            string? text = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.ToArray()) : null; // required alloc
#endif
            T? value = text as T;
            return new Packableqqq<T>(true, true, value, _memory);
        }

        if (typeof(T) == typeof(Octets))
        {
            // unpack binary data
            var data = await UnpackData(_memory, blobStore, cancellation);
            Octets? octets = data.HasValue ? Octets.Wrap(data.Value) : null;
            T? value = octets as T;
            return new Packableqqq<T>(true, true, value, _memory);
        }

        // todo entities
        ThrowUnsupportedTypeException();
        return default; // unreachable
    }

    /// <inheritdoc/>
    public bool Equals(Packableqqq<T> that)
    {
        if (this._isPacked && that._isPacked)
        {
            return this._memory.Span.SequenceEqual(that._memory.Span);
        }
        else if (this._hasValue && that._hasValue)
        {
            var thisValue = this._value;
            var thatValue = that._value;
            if (ReferenceEquals(thatValue, thisValue)) return true;
            if (thatValue is null) return false;
            if (thisValue is null) return false;
            return thatValue.Equals(thisValue);
        }
        else
        {
            // cannot compare!
            return false;
        }
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Packableqqq<T> other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(typeof(Packableqqq<T>), _value);

    /// <inheritdoc/>
    public static bool operator ==(Packableqqq<T> left, Packableqqq<T> right) => left.Equals(right);

    /// <inheritdoc/>
    public static bool operator !=(Packableqqq<T> left, Packableqqq<T> right) => !left.Equals(right);
}

/// <summary>
/// Defines a contract for an entity that supports incremental serialization and deserialization 
/// through a data store, called packing and unpacking, allowing for efficient handling of 
/// large entities with potentially deep object graphs.
/// </summary>
public interface IPackable : IEntityBase
{
    /// <summary>
    /// Returns true if the entity is packed and ready for serialization, otherwise false. 
    /// A packed entity is also frozen and immutable, and can be safely serialized.
    /// </summary>
    bool IsPacked();

    /// <summary>
    /// Prepares the entity for serialization, which includes packing and emitting any large 
    /// strings, binary blobs (Octets) and any referenced entities to the data store.
    /// </summary>
    ValueTask Pack(IBlobStore blobStore, CancellationToken cancellation);

    /// <summary>
    /// Returns true if the entity has been unpacked from the data store, otherwise false. 
    /// </summary>
    bool IsUnpacked();

    /// <summary>
    /// Performs a shallow restore of the entity's state from the data store to the depth 
    /// specified. The default depth is 0, which means only the entity and its local properties
    /// will be restored. To access deeper levels of the entity's state, the caller can specify 
    /// a greater depth, or call UnpackAll to restore the entire state, or make additional 
    /// calls to Unpack with increasing depth as needed.
    /// </summary>
    ValueTask Unpack(IBlobStore blobStore, int depth, CancellationToken cancellation);

    /// <summary>
    /// Performs a full restore of the entity's state from the data store.
    /// </summary>
    ValueTask UnpackAll(IBlobStore blobStore, CancellationToken cancellation);

}
