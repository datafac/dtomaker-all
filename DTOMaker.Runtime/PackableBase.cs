using DataFac.Storage;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DTOMaker.Runtime;

// todo split packable classes into readonly struct pairs
public abstract class PackableBase<T> : IPackable<T> , IEquatable<PackableBase<T>>
    where T : class
{
    public const int PackedSize = 64; // bytes
    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowInvalidMemorySizeException(string paramName) => throw new ArgumentException($"Must be empty or exactly {PackedSize} bytes long.", paramName);
    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowValueNotSetException() => throw new InvalidOperationException("Value not initialized. Have you called Unpack()?");
    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowValueNotPackedException() => throw new InvalidOperationException("Buffer not initialized. Have you called Pack()?");

    private readonly bool _isPacked; public bool IsPacked => _isPacked;
    private readonly bool _hasValue; public bool HasValue => _hasValue;
    protected abstract T? OnGetValue();

    protected abstract (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target);
    protected abstract IPackable<T> OnNewPacked(ReadOnlyMemory<byte> memory);
    protected abstract IPackable<T> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data);

    public async ValueTask<IPackable<T>> Pack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_isPacked) return this;
        if (!_hasValue) ThrowValueNotSetException();

        Memory<byte> target = new byte[PackedSize];
        target.Span.Clear();

        (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) = OnCompressValue(target.Span);

        if (!isNull && !embedded)
        {
            await blobStore.PutBlob(BlobKey.From(target), BlobData.From(compressed), cancellation);
        }

        return OnNewPacked(target);
    }

    public async ValueTask<IPackable<T>> Unpack(IBlobStore blobStore, CancellationToken cancellation)
    {
        if (_hasValue) return this;
        if (!_isPacked) ThrowValueNotPackedException();

        (bool embedded, ReadOnlyMemory<byte>? embeddedData) = BlobHelpers.TryGetEmbedded(_memory);
        if (embedded)
        {
            return embeddedData.HasValue
                ? OnNewUnpacked(false, embeddedData.Value)
                : OnNewUnpacked(true, ReadOnlyMemory<byte>.Empty);
        }
        else
        {
            BlobData blobData = await blobStore.GetBlob(BlobKey.From(_memory), cancellation);
            return blobData.HasValue
                ? OnNewUnpacked(false, BlobHelpers.DecompressData(_memory.Span, blobData.Bytes))
                : OnNewUnpacked(true, ReadOnlyMemory<byte>.Empty);
        }
    }

    public T? Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => OnGetValue();
    }

    protected readonly ReadOnlyMemory<byte> _memory; // todo convert to readonly struct
    public ReadOnlyMemory<byte> Memory
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _memory;
    }

    protected PackableBase(bool hasValue, bool isPacked, ReadOnlyMemory<byte> memory)
    {
        if (!memory.IsEmpty && memory.Length != PackedSize) ThrowInvalidMemorySizeException(nameof(memory));
        _hasValue = hasValue;
        _isPacked = isPacked;
        _memory = memory;
    }
    protected PackableBase(bool hasValue, bool isPacked, ReadOnlySpan<byte> source)
    {
        if (!source.IsEmpty && source.Length != PackedSize) ThrowInvalidMemorySizeException(nameof(source));
        _hasValue = hasValue;
        _isPacked = isPacked;
        _memory = source.ToArray(); // todo alloc!
    }

    public bool Equals(PackableBase<T>? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        return _memory.Span.SequenceEqual(other._memory.Span);
    }
    public override bool Equals(object? obj) => obj is PackableBase<T> other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackableBase<T>));
#if NET5_0_OR_GREATER
        hasher.AddBytes(_memory.Span);
#else
        ReadOnlySpan<byte> span = _memory.Span;
        for (int i = 0; i < span.Length; i++)
        {
            hasher.Add(span[i]);
        }
#endif
        return hasher.ToHashCode();
    }
    public static bool operator ==(PackableBase<T>? left, PackableBase<T>? right) => left is not null ? left.Equals(right) : right is null;
    public static bool operator !=(PackableBase<T>? left, PackableBase<T>? right) => left is not null ? !left.Equals(right) : right is not null;
}
