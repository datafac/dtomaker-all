using DataFac.Memory;
using DataFac.Storage;
using DTOMaker.Models;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DTOMaker.Runtime;

public readonly struct Packable<TEntity> where TEntity : class, IEntityBase
{
    private static string? ValidateEntityType()
    {
        var entityType = typeof(TEntity);
        if (!entityType.IsInterface) return $"Type '{entityType.FullName}' must be an interface.";

        // entity type is valid
        return null;
    }
    private static readonly string? _validationError = ValidateEntityType();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowInvalidMemorySizeException(string paramName)
    {
        throw new ArgumentException($"Must be empty or exactly {PackedSize} bytes long.", paramName);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowInvalidEntityTypeException()
    {
        throw new TypeInitializationException(typeof(TEntity).FullName, new InvalidOperationException(_validationError));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void EnsureEntityTypeIsValid()
    {
        if (_validationError is not null) ThrowInvalidEntityTypeException();
    }

    public const int PackedSize = 64; // bytes
    private readonly ReadOnlyMemory<byte> _memory;
    private readonly TEntity? _value;

    private readonly bool _isPacked;
    private readonly bool _hasValue;

    public TEntity? Value => _value;
    public bool IsPacked => _isPacked;
    public bool HasValue => _hasValue;
    public ReadOnlyMemory<byte> Memory => _memory;

    private Packable(bool hasValue, bool isPacked, TEntity? value, ReadOnlyMemory<byte> memory)
    {
        EnsureEntityTypeIsValid();
        if (!memory.IsEmpty && memory.Length != PackedSize) ThrowInvalidMemorySizeException(nameof(memory));
        _hasValue = hasValue;
        _isPacked = isPacked;
        _value = value;
        _memory = memory;
    }

    public Packable() : this(false, false, null, ReadOnlyMemory<byte>.Empty) { }
    public Packable(TEntity? value) : this(true, false, value, ReadOnlyMemory<byte>.Empty) { }
    public Packable(ReadOnlyMemory<byte> source) : this(false, true, null, source) { }

}

public readonly struct PackableOctets : IEquatable<PackableOctets>
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowInvalidMemorySizeException(string paramName)
    {
        throw new ArgumentException($"Must be empty or exactly {PackedSize} bytes long.", paramName);
    }

    public const int PackedSize = 64; // bytes
    private readonly ReadOnlyMemory<byte> _memory;
    private readonly Octets? _value;

    private readonly bool _isPacked;
    private readonly bool _hasValue;

    public Octets? Value => _value;
    public bool IsPacked => _isPacked;
    public bool HasValue => _hasValue;
    public ReadOnlyMemory<byte> Memory => _memory;

    private PackableOctets(bool hasValue, bool isPacked, Octets? value, ReadOnlyMemory<byte> memory)
    {
        if (!memory.IsEmpty && memory.Length != PackedSize) ThrowInvalidMemorySizeException(nameof(memory));
        _hasValue = hasValue;
        _isPacked = isPacked;
        _value = value;
        _memory = memory;
    }

    public PackableOctets() : this(false, false, null, ReadOnlyMemory<byte>.Empty) { }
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

    public async ValueTask<PackableOctets> Unpack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_hasValue) return this;
        if (!_isPacked) ThrowCannotUnpackException();

        (bool embedded, ReadOnlyMemory<byte>? embeddedData) = BlobHelpers.TryGetEmbedded(_memory);
        ReadOnlyMemory<byte>? data;
        if (embedded)
        {
            data = embeddedData;
        }
        else
        {
            BlobData blobData = await blobStore.GetBlob(BlobKey.From(_memory), cancellation);
            data = blobData.HasValue
                ? BlobHelpers.DecompressData(_memory.Span, blobData.Bytes)
                : (ReadOnlyMemory<byte>?)null;
        }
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
