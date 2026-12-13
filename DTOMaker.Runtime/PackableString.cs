//using DataFac.Storage;
//using System;
//using System.Runtime.CompilerServices;
//using System.Threading;
//using System.Threading.Tasks;

//namespace DTOMaker.Runtime;

//public readonly struct PackableString : IEquatable<PackableString>, INewPackable<PackableString>
//{
//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private static void ThrowInvalidMemorySizeException(string paramName)
//    {
//        throw new ArgumentException($"Must be empty or exactly {PackedSize} bytes long.", paramName);
//    }

//    public const int PackedSize = 64; // bytes
//    private readonly ReadOnlyMemory<byte> _memory;
//    private readonly String? _value;

//    private readonly bool _isPacked;
//    private readonly bool _hasValue;

//    public String? Value => _value;
//    public bool IsPacked => _isPacked;
//    public bool HasValue => _hasValue;
//    public ReadOnlyMemory<byte> Memory => _memory;

//    private PackableString(bool hasValue, bool isPacked, String? value, ReadOnlyMemory<byte> memory)
//    {
//        if (!memory.IsEmpty && memory.Length != PackedSize) ThrowInvalidMemorySizeException(nameof(memory));
//        _hasValue = hasValue;
//        _isPacked = isPacked;
//        _value = value;
//        _memory = memory;
//    }

//    public PackableString() : this(false, false, null, ReadOnlyMemory<byte>.Empty) { }
//    public PackableString(String? value) : this(true, false, value, ReadOnlyMemory<byte>.Empty) { }
//    public PackableString(ReadOnlyMemory<byte> source) : this(false, true, null, source) { }

//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private static void ThrowCannotPackException()
//    {
//        throw new InvalidOperationException("Cannot pack before value is set.");
//    }

//    [MethodImpl(MethodImplOptions.NoInlining)]
//    private static void ThrowCannotUnpackException()
//    {
//        throw new InvalidOperationException("Cannot unpack without packed data.");
//    }

//    /// <summary>
//    /// Prepares the field for serialization, which includes generating an immutable content
//    /// identifier, and compressing and storing the value in the data store.
//    /// </summary>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public async ValueTask<PackableString> Pack(IBlobStore blobStore, CancellationToken cancellation)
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
//            (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(_value, target.Span);
//            if (!embedded)
//            {
//                await blobStore.PutBlob(BlobKey.From(target), BlobData.From(compressed), cancellation);
//            }
//        }
//        return new PackableString(true, true, _value, target);
//    }

//    public async ValueTask<PackableString> Unpack(IBlobStore blobStore, CancellationToken cancellation)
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

//        if (!data.HasValue) return new PackableString(true, true, null, _memory);

//#if NET8_0_OR_GREATER
//        return new PackableString(true, true, System.Text.Encoding.UTF8.GetString(data.Value.Span), _memory);
//#else
//        return new PackableString(true, true, System.Text.Encoding.UTF8.GetString(data.Value.ToArray()), _memory); // required alloc
//#endif
//    }

//    /// <inheritdoc/>
//    public bool Equals(PackableString that)
//    {
//        if (this._isPacked && that._isPacked)
//        {
//            return this._memory.Span.SequenceEqual(that._memory.Span);
//        }
//        else if (this._hasValue && that._hasValue)
//        {
//            var thisValue = this._value;
//            var thatValue = that._value;
//            if (ReferenceEquals(thatValue, thisValue)) return true;
//            if (thatValue is null) return false;
//            if (thisValue is null) return false;
//            return thatValue.Equals(thisValue);
//        }
//        else
//        {
//            // cannot compare!
//            return false;
//        }
//    }

//    /// <inheritdoc/>
//    public override bool Equals(object? obj) => obj is PackableString other && Equals(other);

//    /// <inheritdoc/>
//    public override int GetHashCode() => HashCode.Combine(typeof(PackableString), _value);

//    /// <inheritdoc/>
//    public static bool operator ==(PackableString left, PackableString right) => left.Equals(right);

//    /// <inheritdoc/>
//    public static bool operator !=(PackableString left, PackableString right) => !left.Equals(right);
//}
