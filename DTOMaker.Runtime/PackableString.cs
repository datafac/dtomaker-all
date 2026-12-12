using DataFac.Memory;
using DataFac.Storage;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DTOMaker.Runtime;

public readonly struct PackableString : IEquatable<PackableString>
{
    public const int PackedSize = 64; // bytes
    private readonly ReadOnlyMemory<byte> _memory;
    private readonly String? _value;

    private readonly bool _isPacked;
    private readonly bool _hasValue;

    public String? Value => _value;
    public bool IsPacked => _isPacked;
    public bool HasValue => _hasValue;
    public ReadOnlyMemory<byte> Memory => _memory;

    private PackableString(bool hasValue, bool isPacked, String? value, ReadOnlyMemory<byte> source)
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
    public PackableString(String? value) : this(true, false, value, ReadOnlyMemory<byte>.Empty) { }
    public PackableString(ReadOnlyMemory<byte> source) : this(false, true, null, source) { }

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

    /// <summary>
    /// Prepares the field for serialization, which includes generating an immutable content
    /// identifier, and compressing and storing the value in the data store.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async ValueTask<PackableString> Pack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_isPacked) return this;
        if (!_hasValue) ThrowCannotPackException();

        Memory<byte> target = new byte[PackedSize];
        if (_value is null)
        {
            target.Span.Clear();
        }
        else
        {
            (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(_value, target.Span);
            if (!embedded)
            {
                await blobStore.PutBlob(BlobKey.From(target), BlobData.From(compressed), cancellation);
            }
        }
        return new PackableString(true, true, _value, target);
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

    public async ValueTask<PackableString> Unpack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_hasValue) return this;
        if (!_isPacked) ThrowCannotUnpackException();

        var data = await UnpackData(_memory, blobStore, cancellation);
#if NET8_0_OR_GREATER
        string? value = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.Span) : null;
#else
        string? value = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.ToArray()) : null; // required alloc
#endif
        return new PackableString(true, true, value, _memory);
    }

    /// <inheritdoc/>
    public bool Equals(PackableString that)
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
    public override bool Equals(object? obj) => obj is PackableString other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(typeof(PackableString), _value);

    /// <inheritdoc/>
    public static bool operator ==(PackableString left, PackableString right) => left.Equals(right);

    /// <inheritdoc/>
    public static bool operator !=(PackableString left, PackableString right) => !left.Equals(right);
}

public readonly struct PackableOctets : IEquatable<PackableOctets>
{
    public const int PackedSize = 64; // bytes
    private readonly ReadOnlyMemory<byte> _memory;
    private readonly Octets? _value;

    private readonly bool _isPacked;
    private readonly bool _hasValue;

    public Octets? Value => _value;
    public bool IsPacked => _isPacked;
    public bool HasValue => _hasValue;
    public ReadOnlyMemory<byte> Memory => _memory;

    private PackableOctets(bool hasValue, bool isPacked, Octets? value, ReadOnlyMemory<byte> source)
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
    public PackableOctets(Octets? value) : this(true, false, value, ReadOnlyMemory<byte>.Empty) { }
    public PackableOctets(ReadOnlyMemory<byte> source) : this(false, true, null, source) { }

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

    /// <summary>
    /// Prepares the field for serialization, which includes generating an immutable content
    /// identifier, and compressing and storing the value in the data store.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async ValueTask<PackableOctets> Pack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_isPacked) return this;
        if (!_hasValue) ThrowCannotPackException();

        Memory<byte> target = new byte[PackedSize];
        if (_value is null)
        {
            target.Span.Clear();
        }
        else
        {
            (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_value.AsMemory(), target.Span);
            if (!embedded)
            {
                await blobStore.PutBlob(BlobKey.From(target), BlobData.From(compressed), cancellation);
            }
        }
        return new PackableOctets(true, true, _value, target);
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

    public async ValueTask<PackableOctets> Unpack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_hasValue) return this;
        if (!_isPacked) ThrowCannotUnpackException();

        // unpack binary data
        var data = await UnpackData(_memory, blobStore, cancellation);
        Octets? value = data.HasValue ? Octets.Wrap(data.Value) : null;
        return new PackableOctets(true, true, value, _memory);
    }

    /// <inheritdoc/>
    public bool Equals(PackableOctets that)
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
    public override bool Equals(object? obj) => obj is PackableOctets other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(typeof(PackableOctets), _value);

    /// <inheritdoc/>
    public static bool operator ==(PackableOctets left, PackableOctets right) => left.Equals(right);

    /// <inheritdoc/>
    public static bool operator !=(PackableOctets left, PackableOctets right) => !left.Equals(right);
}
