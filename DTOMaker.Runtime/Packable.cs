//using DataFac.Memory;
//using DataFac.Storage;
//using DTOMaker.Models;
//using System;
//using System.Runtime.CompilerServices;
//using System.Threading;
//using System.Threading.Tasks;

//namespace DTOMaker.Runtime;

//public readonly struct Packable<TEntity> : INewPackable<Packable<TEntity>>
//    where TEntity : class, IEntityBase
//{
//    private static Func<ReadOnlyMemory<byte>, TEntity?>? GetDeserializer()
//    {
//        // todo

//        return null;
//    }

//    private static readonly Func<ReadOnlyMemory<byte>, TEntity?>? _deserializer = GetDeserializer();

//    private static string? ValidateEntityType()
//    {
//        var entityType = typeof(TEntity);
//        if (!entityType.IsInterface) return $"Entity type '{entityType.FullName}' is not an interface.";
//        if (entityType == typeof(IEntityBase)) return "Entity type must not be IEntityBase.";
//        if (_deserializer is null) return $"Entity type '{entityType.FullName}' does not have a registered deserializer.";

//        // entity type is valid
//        return null;
//    }

//    private static readonly string? _validationError = ValidateEntityType();

//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private static void ThrowInvalidMemorySizeException(string paramName) => throw new ArgumentException($"Must be empty or exactly {PackedSize} bytes long.", paramName);
//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private static void ThrowInvalidEntityTypeException() => throw new TypeInitializationException(typeof(TEntity).FullName, new InvalidOperationException(_validationError));
//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private static void ThrowCannotPackException() => throw new InvalidOperationException("Cannot pack before value is set.");
//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private static void ThrowCannotUnpackException() => throw new InvalidOperationException("Cannot unpack without packed data.");

//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    private static void EnsureEntityTypeIsValid()
//    {
//        if (_validationError is not null) ThrowInvalidEntityTypeException();
//    }

//    public const int PackedSize = 64; // bytes
//    private readonly ReadOnlyMemory<byte> _memory;
//    private readonly TEntity? _value;

//    private readonly bool _isPacked;
//    private readonly bool _hasValue;

//    public TEntity? Value => _value;
//    public bool IsPacked => _isPacked;
//    public bool HasValue => _hasValue;
//    public ReadOnlyMemory<byte> Memory => _memory;

//    private Packable(bool hasValue, bool isPacked, TEntity? value, ReadOnlyMemory<byte> memory)
//    {
//        EnsureEntityTypeIsValid();
//        if (!memory.IsEmpty && memory.Length != PackedSize) ThrowInvalidMemorySizeException(nameof(memory));
//        _hasValue = hasValue;
//        _isPacked = isPacked;
//        _value = value;
//        _memory = memory;
//    }

//    public Packable() : this(false, false, null, ReadOnlyMemory<byte>.Empty) { }
//    public Packable(TEntity? value) : this(true, false, value, ReadOnlyMemory<byte>.Empty) { }
//    public Packable(ReadOnlyMemory<byte> source) : this(false, true, null, source) { }

//    public async ValueTask<Packable<TEntity>> Pack(IBlobStore blobStore, CancellationToken cancellation)
//    {
//        if (_isPacked) return this;
//        if (!_hasValue) ThrowCannotPackException();

//        Memory<byte> target = new byte[PackedSize];
//        if (_value is null)
//        {
//            target.Span.Clear();
//        }
//        else
//        {
//            var bytes = _value.Serialize();
//            (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(bytes, target.Span);
//            if (!embedded)
//            {
//                await blobStore.PutBlob(BlobKey.From(target), BlobData.From(compressed), cancellation);
//            }
//        }
//        return new Packable<TEntity>(true, true, _value, target);
//    }

//    public async ValueTask<Packable<TEntity>> Unpack(IBlobStore blobStore, CancellationToken cancellation)
//    {
//        if (_hasValue) return this;
//        if (!_isPacked) ThrowCannotUnpackException();

//        (bool embedded, ReadOnlyMemory<byte>? embeddedData) = BlobHelpers.TryGetEmbedded(_memory);
//        ReadOnlyMemory<byte>? data;
//        if (embedded)
//        {
//            data = embeddedData;
//        }
//        else
//        {
//            BlobData blobData = await blobStore.GetBlob(BlobKey.From(_memory), cancellation);
//            data = blobData.HasValue
//                ? BlobHelpers.DecompressData(_memory.Span, blobData.Bytes)
//                : (ReadOnlyMemory<byte>?)null;
//        }
//        if (data.HasValue)
//        {
//            TEntity? value = _deserializer!(data.Value);
//            return new Packable<TEntity>(true, true, value, _memory);
//        }
//        else
//        {
//            return new Packable<TEntity>(true, true, null, _memory);
//        }
//    }

//}
