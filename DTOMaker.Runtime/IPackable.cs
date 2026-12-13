using DataFac.Memory;
using DataFac.Storage;
using DTOMaker.Models;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DTOMaker.Runtime;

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

public interface INewPackable<T>
{
    bool HasValue { get; }
    bool IsPacked { get; }

    /// <summary>
    /// Embeds the unpacked value into a 64-byte buffer if it fits. If not, saves the value 
    /// in the given blob store and embeds the immutable content identifier into the buffer.
    /// </summary>
    /// <param name="blobStore">The blob store that receives the packed value or content identifier.</param>
    /// <param name="cancellation">A cancellation token that can cancel the packing operation.</param>
    /// <returns>A task that represents the packing operation.</returns>
    ValueTask<T> Pack(IBlobStore blobStore, CancellationToken cancellation);

    ValueTask<T> Unpack(IBlobStore blobStore, CancellationToken cancellation);
}

// -------------------- model definitions --------------------
public interface IPackable2<TPublic> where TPublic : class
{
    bool IsPacked { get; }
    bool HasValue { get; }
    TPublic? Value { get; }
    ReadOnlyMemory<byte> Memory { get; }

    /// <summary>
    /// Embeds the unpacked value into a 64-byte buffer if it fits. If not, saves the value 
    /// in the given blob store and embeds the immutable content identifier into the buffer.
    /// </summary>
    /// <param name="blobStore">The blob store that receives the packed value or content identifier.</param>
    /// <param name="cancellation">A cancellation token that can cancel the packing operation.</param>
    /// <returns>A task that represents the packing operation.</returns>
    ValueTask<IPackable2<TPublic>> Pack(IBlobStore blobStore, CancellationToken cancellation);

    ValueTask<IPackable2<TPublic>> Unpack(IBlobStore blobStore, CancellationToken cancellation);
}

// -------------------- common implementation --------------------

public abstract class Packable2Base<T> : IPackable2<T> where T : class
{
    public const int PackedSize = 64; // bytes
    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowInvalidMemorySizeException(string paramName) => throw new ArgumentException($"Must be empty or exactly {PackedSize} bytes long.", paramName);
    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowValueNotSetException() => throw new InvalidOperationException("Value not initialized. Have you called Unpack()?");
    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowValueNotPackedException() => throw new InvalidOperationException("Buffer not initialized. Have you called Pack()?");

    private readonly bool _isPacked; public bool IsPacked => _isPacked;
    private readonly bool _hasValue; public bool HasValue => _hasValue;
    protected abstract T? OnGetValue();

    protected abstract (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target);
    protected abstract IPackable2<T> OnNewPacked(ReadOnlyMemory<byte> memory);
    protected abstract IPackable2<T> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data);

    public async ValueTask<IPackable2<T>> Pack(IBlobStore blobStore, CancellationToken cancellation)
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

    public async ValueTask<IPackable2<T>> Unpack(IBlobStore blobStore, CancellationToken cancellation)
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

    protected readonly ReadOnlyMemory<byte> _memory;
    public ReadOnlyMemory<byte> Memory
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _memory;
    }

    protected Packable2Base(bool hasValue, bool isPacked, ReadOnlyMemory<byte> memory)
    {
        if (!memory.IsEmpty && memory.Length != PackedSize) ThrowInvalidMemorySizeException(nameof(memory));
        _hasValue = hasValue;
        _isPacked = isPacked;
        _memory = memory;
    }
}
public sealed class Packable2String : Packable2Base<string>
{
    private readonly string? _value;
    protected override string? OnGetValue() => _value;

    public Packable2String(ReadOnlyMemory<byte> memory) : base(false, true, memory) => _value = null;
    public Packable2String(string? value) : base(true, false, ReadOnlyMemory<byte>.Empty) => _value = value;
    private Packable2String(bool hasValue, bool isPacked, string? value, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _value = value;
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_value is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(_value, target);
        return (false, embedded, compressed);
    }

    protected override IPackable2<string> OnNewPacked(ReadOnlyMemory<byte> memory) => new Packable2String(true, true, _value, memory);
    protected override IPackable2<string> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        if (valueIsNull) return new Packable2String(true, true, null, _memory);
#if NET5_0_OR_GREATER
        string value = System.Text.Encoding.UTF8.GetString(data.Span);
#else
        string value = System.Text.Encoding.UTF8.GetString(data.ToArray()); // required alloc
#endif
        return new Packable2String(true, true, value, _memory);
    }
}

public sealed class Packable2Octets : Packable2Base<Octets>
{
    private readonly Octets? _value;
    protected override Octets? OnGetValue() => _value;

    public Packable2Octets(ReadOnlyMemory<byte> memory) : base(false, true, memory) => _value = null;
    public Packable2Octets(Octets? value) : base(true, false, ReadOnlyMemory<byte>.Empty) => _value = value;
    private Packable2Octets(bool hasValue, bool isPacked, Octets? value, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _value = value;
    protected override IPackable2<Octets> OnNewPacked(ReadOnlyMemory<byte> memory) => new Packable2Octets(true, true, _value, memory);
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_value is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_value.AsMemory(), target);
        return (false, embedded, compressed);
    }
    protected override IPackable2<Octets> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        return valueIsNull
            ? new Packable2Octets(true, true, null, _memory)
            : new Packable2Octets(true, true, Octets.Wrap(data), _memory);
    }
}

// -------------------- model definitions --------------------

public interface ITestClass1 : IEntityBase
{
}
public interface ITestClass2 : IEntityBase
{
    IPackable2<string> StringField { get; }
    IPackable2<Octets> BinaryField { get; }
    IPackable2<ITestClass1> EntityField { get; }
}

// -------------------- NetStrux implementation --------------------
public sealed class Packable2Entity<TPublic, TConcrete> : Packable2Base<TPublic>
    where TPublic : class, IEntityBase
    where TConcrete : TPublic, IBinarySerializable<TConcrete> //, todo DTOMaker.Runtime.NetStrux.EntityBase
{
    private readonly TConcrete? _concrete;
    protected override TPublic? OnGetValue() => _concrete;

    public Packable2Entity(ReadOnlyMemory<byte> memory) : base(false, true, memory) => _concrete = default;
    public Packable2Entity(TConcrete? concrete) : base(true, false, ReadOnlyMemory<byte>.Empty) => _concrete = concrete;
    private Packable2Entity(bool hasValue, bool isPacked, TConcrete? concrete, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _concrete = concrete;
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_concrete is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_concrete.Serialize(), target);
        return (false, embedded, compressed);
    }

    protected override IPackable2<TPublic> OnNewPacked(ReadOnlyMemory<byte> memory) => new Packable2Entity<TPublic, TConcrete>(true, true, _concrete, memory);

    protected override IPackable2<TPublic> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        TConcrete? concrete = default;
        if (!valueIsNull)
        {
#if NET5_0_OR_GREATER
            concrete = TConcrete.DeserializeFrom(data.Span);
#else
            // todo provide a factory method for this
            throw new NotImplementedException($"Type '{typeof(TConcrete).FullName}' does not implement static abstract method: DeserializeFrom");
#endif
        }
        return new Packable2Entity<TPublic, TConcrete>(true, true, concrete, _memory);
    }
}

public sealed class TestClass1 // : todo DTOMaker.Runtime.NetStrux.EntityBase
{

}
