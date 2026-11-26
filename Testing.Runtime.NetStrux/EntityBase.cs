using DataFac.Memory;
using DataFac.Storage;
using DTOMaker.Models;
using System;
using System.Buffers.Binary;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DTOMaker.Runtime.NetStrux
{
    public abstract class EntityBase : IEntityBase, IPackable, IEquatable<EntityBase>
    {
        [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowIsFrozenException(string? methodName) => throw new InvalidOperationException($"Cannot set {methodName} when frozen.");
        [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowIsNotFrozenException(string? methodName) => throw new InvalidOperationException($"Cannot call {methodName} when not frozen.");
        [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowIsNotPackedException(string? methodName) => throw new InvalidOperationException($"Cannot call {methodName} when not packed.");
        [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowInvalidDataException(string? typeName, string message) => throw new InvalidDataException($"{typeName}: {message}");

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected static void CheckMapIsValid(Type type, string? message)
        {
            if (message is not null) ThrowInvalidDataException(type.FullName, message);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void ThrowIfFrozen([CallerMemberName] string? methodName = null)
        {
            if (_frozen) EntityBase.ThrowIsFrozenException(methodName);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void ThrowIfNotFrozen([CallerMemberName] string? methodName = null)
        {
            if (!_frozen) EntityBase.ThrowIsNotFrozenException(methodName);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void ThrowIfNotPacked([CallerMemberName] string? methodName = null)
        {
            if (!_packed) ThrowIsNotPackedException(methodName);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected T IfNotFrozen<T>(in T value, [CallerMemberName] string? methodName = null)
        {
            if (_frozen) EntityBase.ThrowIsFrozenException(methodName);
            return value;
        }

        private volatile bool _frozen;
        public bool IsFrozen() => _frozen;
        protected virtual void OnFreeze() { }
        public void Freeze()
        {
            if (_frozen) return;
            if (!_packed) EntityBase.ThrowIsNotPackedException(nameof(Freeze));
            OnFreeze();
            _frozen = true;
        }

        protected abstract IEntityBase OnShallowCopy();
        public IEntityBase ShallowCopy() => OnShallowCopy();

        // todo? reserve header
        private BlockB004 _block = default;
        public static readonly int BlockOffset = 0;
        public static readonly int BlockLength = 4; // todo _block.StaticSize
        public static readonly int TotalLength = BlockOffset + BlockLength;

        protected readonly struct Header
        {
            public readonly int EntityId;
            public Header(int entityId)
            {
                EntityId = entityId;
            }
        }
        protected static Header GetHeader(ReadOnlySpan<byte> buffer)
        {
            int entityId = BinaryPrimitives.ReadInt32LittleEndian(buffer);
            return new Header(entityId);
        }

        public int GetEntityId() => _block.Int32ValueLE;
        protected EntityBase(int entityId) => _block.Int32ValueLE = entityId;
        protected EntityBase(int entityId, ReadOnlySpan<byte> _) => _block.Int32ValueLE = entityId;
        protected EntityBase(EntityBase source) => _block.Int32ValueLE = source.GetEntityId();

        /// <summary>
        /// When implemented in a derived class, serializes the entity's data into a byte array.
        /// </summary>
        /// <returns></returns>
        protected virtual void OnSerialize(Span<byte> target)
        {
            _block.WriteTo(target.Slice(BlockOffset, BlockLength));
        }

        protected abstract ReadOnlyMemory<byte> OnOuterSerialize();

        public ReadOnlyMemory<byte> SerializeSync()
        {
            ThrowIfNotPacked();
            var buffer = OnOuterSerialize();
            return buffer;
        }

        private volatile bool _packed;
        /// <inheritdoc/>
        public bool IsPacked() => _packed;
        /// <inheritdoc/>
        protected virtual ValueTask OnPack(IBlobStore blobStore, CancellationToken cancellation) => default;
        /// <inheritdoc/>
        public async ValueTask Pack(IBlobStore blobStore, CancellationToken cancellation)
        {
            if (_frozen) return;
            if (_packed) return;
            await OnPack(blobStore, cancellation);
            _packed = true;
            OnFreeze();
            _frozen = true;
            _unpacked = true;
        }

        private volatile bool _unpacked;
        /// <inheritdoc/>
        public bool IsUnpacked() => _unpacked;
        /// <inheritdoc/>
        protected virtual ValueTask OnUnpack(IBlobStore blobStore, int depth, CancellationToken cancellation) => default;
        /// <inheritdoc/>
        public async ValueTask Unpack(IBlobStore blobStore, int depth, CancellationToken cancellation)
        {
            ThrowIfNotFrozen();
            if (depth < 0) return;
            if (_unpacked) return;
            await OnUnpack(blobStore, depth, cancellation);
            _unpacked = true;
        }
        /// <inheritdoc/>
        public ValueTask UnpackAll(IBlobStore blobStore, CancellationToken cancellation) => Unpack(blobStore, int.MaxValue, cancellation);

        /// <summary>
        /// Determines whether the this entity is equal to another entity of the same type.
        /// </summary>
        public bool Equals(EntityBase? other) => true;
        /// <summary>
        /// Determines whether the this entity is equal to another entity of the same type.
        /// </summary>
        public override bool Equals(object? obj) => obj is EntityBase;
        /// <summary>
        /// The hash function for the current entity.
        /// </summary>
        public override int GetHashCode() => HashCode.Combine<Type>(typeof(EntityBase));
    }

    public enum Fill
    {
        Zero,
        Part,
        Full
    }
    public sealed class BinaryMap
    {
        public Fill State { get; }
        public BinaryMap? A { get; }
        public BinaryMap? B { get; }

        private readonly sbyte _lenLog2;
        public int SizeInBits => PowerOf2(_lenLog2);
        public (int ByteCount, int BitsRemain) Sizes => (SizeInBits / 8, SizeInBits % 8);

        private readonly struct Result
        {
            public readonly bool Found;
            public readonly BinaryMap? NewMap;
            public readonly int Offset;
            public Result(bool found, BinaryMap? newMap, int offset)
            {
                Found = found;
                NewMap = newMap;
                Offset = offset;
            }
        }

        /// <summary>
        /// Default initial map contains 2^3 or 8 bits (1 byte)
        /// </summary>
        public static BinaryMap Empty { get; } = new BinaryMap(3, Fill.Zero, null, null);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int PowerOf2(sbyte x)
        {
            return 1 << x;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static sbyte Log2(int x)
        {
            sbyte result = 0;
            int test = 1;
            while (test < x)
            {
                result += 1;
                test *= 2;
            }
            return result;
        }

        private BinaryMap(sbyte lenLog2, Fill fill, BinaryMap? a, BinaryMap? b)
        {
            if (lenLog2 < 0)
                throw new ArgumentOutOfRangeException(nameof(lenLog2), lenLog2, $"Must be >= 0");
            _lenLog2 = lenLog2;
            A = a;
            B = b;
            State = fill;
        }

        public BinaryMap Expand()
        {
            var currentSizeInBytes = PowerOf2(_lenLog2) / 8;
            if (_lenLog2 >= 16)
                throw new InvalidOperationException($"Cannot expand block map beyond 8KiB (yet)");
            switch (State)
            {
                case Fill.Zero:
                    return new BinaryMap((sbyte)(_lenLog2 + 1), Fill.Zero, null, null);
                case Fill.Part:
                    return new BinaryMap((sbyte)(_lenLog2 + 1), Fill.Part, this, new BinaryMap(_lenLog2, Fill.Zero, null, null));
                case Fill.Full:
                    return new BinaryMap((sbyte)(_lenLog2 + 1), Fill.Part, this, new BinaryMap(_lenLog2, Fill.Zero, null, null));
                default:
                    throw new ArgumentOutOfRangeException(nameof(State), State, null);
            }
        }

        private static Fill CalcFill(Fill? a, Fill? b)
        {
            Fill ax = a ?? Fill.Zero;
            Fill bx = b ?? Fill.Zero;
            if (ax == Fill.Zero && bx == Fill.Zero)
                return Fill.Zero;
            if (ax == Fill.Full && bx == Fill.Full)
                return Fill.Full;
            return Fill.Part;
        }

        private Result assignField(sbyte bitlenLog2)
        {
            if (bitlenLog2 > _lenLog2)
                return new Result(false, null, 0);
            if (State == Fill.Full)
                return new Result(false, null, 0);
            if (bitlenLog2 == _lenLog2)
            {
                if (State == Fill.Zero)
                    return new Result(true, new BinaryMap(_lenLog2, Fill.Full, null, null), 0);
                else
                    return new Result(false, null, 0);
            }
            // check legs
            int half = 0;
            {
                var a = A ?? new BinaryMap((sbyte)(_lenLog2 - 1), Fill.Zero, null, null);
                var x = a.assignField(bitlenLog2);
                if (x.Found)
                    return new Result(true, new BinaryMap(_lenLog2, CalcFill(x.NewMap?.State, B?.State), x.NewMap, B), x.Offset);
                half = a.SizeInBits;
            }
            {
                var b = B ?? new BinaryMap((sbyte)(_lenLog2 - 1), Fill.Zero, null, null);
                var x = b.assignField(bitlenLog2);
                if (x.Found)
                    return new Result(true, new BinaryMap(_lenLog2, CalcFill(A?.State, x.NewMap?.State), A, x.NewMap), half + x.Offset);
            }
            return new Result(false, null, 0);
        }

        /// <summary>
        /// Finds and assigns a field of the given size (in bits).
        /// </summary>
        /// <param name="lengthInBits">The length of the field to assign (eg. byte = 8 bits, Int32 = 32 bits)</param>
        /// <returns>An updated map conatining the assignment.</returns>
        public (BinaryMap, int) AssignField(int lengthInBits)
        {
            const int maxLengthInBits = 8 * 1024 * 8; // 64KiB * 8 bits
            if (lengthInBits <= 0)
                throw new ArgumentOutOfRangeException(nameof(lengthInBits), lengthInBits, $"Must be > 0");
            if (lengthInBits > maxLengthInBits)
                throw new InvalidOperationException($"Cannot add fields larger than 8KiB (yet)");
            sbyte lengthLog2 = Log2(lengthInBits);
            bool found = false;
            BinaryMap? map = this;
            int offset = 0;
            while (!found)
            {
                var x = map!.assignField(lengthLog2);
                found = x.Found;
                if (found)
                {
                    map = x.NewMap;
                    offset = x.Offset;
                }
                else
                {
                    map = map.Expand();
                }
            }
            return (map!, offset);
        }
    }
    public sealed class BitAddress
    {
        public int Instance { get; }
        public int Position { get; }
        public int FieldOffset { get; }
        public int FieldLength { get; }
        public BitAddress(int instance, int position, int fieldOffset, int fieldLength)
        {
            Instance = instance;
            Position = position;
            FieldOffset = fieldOffset;
            FieldLength = fieldLength;
        }
    }
    internal abstract class SpanReaderWriter<T>
    {
        protected abstract T OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset);
        public T ReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset) => OnReadFromSpan(blockSpan, valueOffset, valueLength, flagsOffset);
        protected abstract void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, T value);
        public void WriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, T value)=> OnWriteToSpan(blockSpan, valueOffset, valueLength, flagsOffset, value);
    }
    internal sealed class SpanReaderWriter_OptionalBoolean : SpanReaderWriter<Boolean?>
    {
        private static readonly SpanReaderWriter_OptionalBoolean _instance = new();
        public static SpanReaderWriter_OptionalBoolean Instance => _instance;
        protected sealed override Boolean? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return blockSpan[flagsOffset] == 0 ? null : (blockSpan[valueOffset] != 0);
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Boolean? value)
        {
            if (value.HasValue)
            {
                blockSpan[flagsOffset] = (byte)1;
                blockSpan[valueOffset] = value.Value ? (byte)1 : (byte)0;
            }
            else
            {
                blockSpan[flagsOffset] = (byte)0;
                blockSpan[valueOffset] = (byte)0;
            }
        }
    }
    internal sealed class SpanReaderWriter_RequiredBoolean : SpanReaderWriter<Boolean>
    {
        private static readonly SpanReaderWriter_RequiredBoolean _instance = new();
        public static SpanReaderWriter_RequiredBoolean Instance => _instance;
        protected sealed override Boolean OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return (blockSpan[valueOffset] != 0);
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Boolean value)
        {
            blockSpan[valueOffset] = value ? (byte)1 : (byte)0;
        }
    }
    internal sealed class SpanReaderWriter_OptionalByte : SpanReaderWriter<Byte?>
    {
        private static readonly SpanReaderWriter_OptionalByte _instance = new();
        public static SpanReaderWriter_OptionalByte Instance => _instance;
        protected sealed override Byte? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return blockSpan[flagsOffset] == 0 ? null : (Byte)blockSpan[valueOffset];
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Byte? value)
        {
            if (value.HasValue)
            {
                blockSpan[flagsOffset] = (byte)1;
                blockSpan[valueOffset] = (byte)value.Value;
            }
            else
            {
                blockSpan[flagsOffset] = (byte)0;
                blockSpan[valueOffset] = (byte)0;
            }
        }
    }
    internal sealed class SpanReaderWriter_RequiredByte : SpanReaderWriter<Byte>
    {
        private static readonly SpanReaderWriter_RequiredByte _instance = new();
        public static SpanReaderWriter_RequiredByte Instance => _instance;
        protected sealed override Byte OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return (Byte)blockSpan[valueOffset];
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Byte value)
        {
            blockSpan[valueOffset] = (byte)value;
        }
    }
    internal sealed class SpanReaderWriter_OptionalSByte : SpanReaderWriter<SByte?>
    {
        private static readonly SpanReaderWriter_OptionalSByte _instance = new();
        public static SpanReaderWriter_OptionalSByte Instance => _instance;
        protected sealed override SByte? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return blockSpan[flagsOffset] == 0 ? null : (SByte)blockSpan[valueOffset];
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, SByte? value)
        {
            if (value.HasValue)
            {
                blockSpan[flagsOffset] = (byte)1;
                blockSpan[valueOffset] = (byte)value.Value;
            }
            else
            {
                blockSpan[flagsOffset] = (byte)0;
                blockSpan[valueOffset] = (byte)0;
            }
        }
    }
    internal sealed class SpanReaderWriter_RequiredSByte : SpanReaderWriter<SByte>
    {
        private static readonly SpanReaderWriter_RequiredSByte _instance = new();
        public static SpanReaderWriter_RequiredSByte Instance => _instance;
        protected sealed override SByte OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return (SByte)blockSpan[valueOffset];
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, SByte value)
        {
            blockSpan[valueOffset] = (byte)value;
        }
    }
    internal sealed class SpanReaderWriter_OptionalInt16 : SpanReaderWriter<Int16?>
    {
        private static readonly SpanReaderWriter_OptionalInt16 _instance = new();
        public static SpanReaderWriter_OptionalInt16 Instance => _instance;
        protected sealed override Int16? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_Int16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int16? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_Int16_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredInt16 : SpanReaderWriter<Int16>
    {
        private static readonly SpanReaderWriter_RequiredInt16 _instance = new();
        public static SpanReaderWriter_RequiredInt16 Instance => _instance;
        protected sealed override Int16 OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_Int16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int16 value)
        {
            Codec_Int16_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
    internal sealed class SpanReaderWriter_OptionalInt32 : SpanReaderWriter<Int32?>
    {
        private static readonly SpanReaderWriter_OptionalInt32 _instance = new();
        public static SpanReaderWriter_OptionalInt32 Instance => _instance;
        protected sealed override Int32? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_Int32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int32? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_Int32_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredInt32 : SpanReaderWriter<Int32>
    {
        private static readonly SpanReaderWriter_RequiredInt32 _instance = new();
        public static SpanReaderWriter_RequiredInt32 Instance => _instance;
        protected sealed override Int32 OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_Int32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int32 value)
        {
            Codec_Int32_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
    internal sealed class SpanReaderWriter_OptionalInt64 : SpanReaderWriter<Int64?>
    {
        private static readonly SpanReaderWriter_OptionalInt64 _instance = new();
        public static SpanReaderWriter_OptionalInt64 Instance => _instance;
        protected sealed override Int64? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_Int64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int64? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_Int64_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredInt64 : SpanReaderWriter<Int64>
    {
        private static readonly SpanReaderWriter_RequiredInt64 _instance = new();
        public static SpanReaderWriter_RequiredInt64 Instance => _instance;
        protected sealed override Int64 OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_Int64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int64 value)
        {
            Codec_Int64_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
    internal sealed class SpanReaderWriter_OptionalUInt16 : SpanReaderWriter<UInt16?>
    {
        private static readonly SpanReaderWriter_OptionalUInt16 _instance = new();
        public static SpanReaderWriter_OptionalUInt16 Instance => _instance;
        protected sealed override UInt16? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_UInt16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt16? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_UInt16_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredUInt16 : SpanReaderWriter<UInt16>
    {
        private static readonly SpanReaderWriter_RequiredUInt16 _instance = new();
        public static SpanReaderWriter_RequiredUInt16 Instance => _instance;
        protected sealed override UInt16 OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_UInt16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt16 value)
        {
            Codec_UInt16_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
    internal sealed class SpanReaderWriter_OptionalUInt32 : SpanReaderWriter<UInt32?>
    {
        private static readonly SpanReaderWriter_OptionalUInt32 _instance = new();
        public static SpanReaderWriter_OptionalUInt32 Instance => _instance;
        protected sealed override UInt32? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_UInt32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt32? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_UInt32_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredUInt32 : SpanReaderWriter<UInt32>
    {
        private static readonly SpanReaderWriter_RequiredUInt32 _instance = new();
        public static SpanReaderWriter_RequiredUInt32 Instance => _instance;
        protected sealed override UInt32 OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_UInt32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt32 value)
        {
            Codec_UInt32_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
    internal sealed class SpanReaderWriter_OptionalUInt64 : SpanReaderWriter<UInt64?>
    {
        private static readonly SpanReaderWriter_OptionalUInt64 _instance = new();
        public static SpanReaderWriter_OptionalUInt64 Instance => _instance;
        protected sealed override UInt64? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_UInt64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt64? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_UInt64_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredUInt64 : SpanReaderWriter<UInt64>
    {
        private static readonly SpanReaderWriter_RequiredUInt64 _instance = new();
        public static SpanReaderWriter_RequiredUInt64 Instance => _instance;
        protected sealed override UInt64 OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_UInt64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt64 value)
        {
            Codec_UInt64_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
#if NET5_0_OR_GREATER
    internal sealed class SpanReaderWriter_OptionalHalf : SpanReaderWriter<Half?>
    {
        private static readonly SpanReaderWriter_OptionalHalf _instance = new();
        public static SpanReaderWriter_OptionalHalf Instance => _instance;
        protected sealed override Half? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_Half_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Half? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_Half_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredHalf : SpanReaderWriter<Half>
    {
        private static readonly SpanReaderWriter_RequiredHalf _instance = new();
        public static SpanReaderWriter_RequiredHalf Instance => _instance;
        protected sealed override Half OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_Half_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Half value)
        {
            Codec_Half_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
#endif
    internal sealed class SpanReaderWriter_OptionalSingle : SpanReaderWriter<Single?>
    {
        private static readonly SpanReaderWriter_OptionalSingle _instance = new();
        public static SpanReaderWriter_OptionalSingle Instance => _instance;
        protected sealed override Single? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_Single_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Single? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_Single_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredSingle : SpanReaderWriter<Single>
    {
        private static readonly SpanReaderWriter_RequiredSingle _instance = new();
        public static SpanReaderWriter_RequiredSingle Instance => _instance;
        protected sealed override Single OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_Single_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Single value)
        {
            Codec_Single_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
    internal sealed class SpanReaderWriter_OptionalDouble : SpanReaderWriter<Double?>
    {
        private static readonly SpanReaderWriter_OptionalDouble _instance = new();
        public static SpanReaderWriter_OptionalDouble Instance => _instance;
        protected sealed override Double? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            if (blockSpan[flagsOffset] == 0) return null;
            return Codec_Double_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Double? value)
        {
            blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            if (value.HasValue) Codec_Double_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
        }
    }
    internal sealed class SpanReaderWriter_RequiredDouble : SpanReaderWriter<Double>
    {
        private static readonly SpanReaderWriter_RequiredDouble _instance = new();
        public static SpanReaderWriter_RequiredDouble Instance => _instance;
        protected sealed override Double OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            return Codec_Double_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Double value)
        {
            Codec_Double_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
        }
    }
    internal sealed class SpanReaderWriter_OptionalString : SpanReaderWriter<String?>
    {
        private static readonly SpanReaderWriter_OptionalString _instance = new();
        public static SpanReaderWriter_OptionalString Instance => _instance;
        protected sealed override String? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            int length = (int)valueSpan[0] - 1;
            if (length == -1) return null;
            if (length == 0) return string.Empty;
#if NET5_0_OR_GREATER
            return Encoding.UTF8.GetString(valueSpan.Slice(1, length));
#else
            return Encoding.UTF8.GetString(valueSpan.Slice(1, length).ToArray());
#endif
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, String? value)
        {
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            valueSpan.Clear();
            if (value is null) return;
            if (value.Length == 0)
            {
                valueSpan[0] = 1;
            }
            else
            {
#if NET5_0_OR_GREATER
                int length = Encoding.UTF8.GetBytes(value, valueSpan.Slice(1));
                valueSpan[0] = (byte)(length + 1);
#else
                byte[] bytes = Encoding.UTF8.GetBytes(value);
                bytes.AsSpan().CopyTo(valueSpan.Slice(1));
                valueSpan[0] = (byte)(bytes.Length + 1);
#endif
            }
        }
    }
    internal sealed class SpanReaderWriter_OptionalOctets : SpanReaderWriter<Octets?>
    {
        private static readonly SpanReaderWriter_OptionalOctets _instance = new();
        public static SpanReaderWriter_OptionalOctets Instance => _instance;
        protected sealed override Octets? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
        {
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            int length = (int)valueSpan[0] - 1;
            if (length == -1) return null;
            if (length == 0) return Octets.Empty;
            return new Octets(valueSpan.Slice(1, length));
        }

        protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Octets? value)
        {
            var valueSpan = blockSpan.Slice(valueOffset, valueLength);
            valueSpan.Clear();
            if (value is null) return;
            if (value.Length == 0)
            {
                valueSpan[0] = 1;
            }
            else
            {
                value.CopyTo(valueSpan.Slice(1));
                valueSpan[0] = (byte)(value.Length + 1);
            }
        }
    }
    internal static class CodecFactory
    {
        public static SpanReaderWriter<T> GetCodec<T>()
        {
            // todo: Guid, Decimal, Int128, String, Octets
            if (typeof(T) == typeof(Boolean)) return SpanReaderWriter_RequiredBoolean.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Boolean?)) return SpanReaderWriter_OptionalBoolean.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(SByte)) return SpanReaderWriter_RequiredSByte.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(SByte?)) return SpanReaderWriter_OptionalSByte.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Byte)) return SpanReaderWriter_RequiredByte.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Byte?)) return SpanReaderWriter_OptionalByte.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Int16)) return SpanReaderWriter_RequiredInt16.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Int16?)) return SpanReaderWriter_OptionalInt16.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Int32)) return SpanReaderWriter_RequiredInt32.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Int32?)) return SpanReaderWriter_OptionalInt32.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Int64)) return SpanReaderWriter_RequiredInt64.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Int64?)) return SpanReaderWriter_OptionalInt64.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(UInt16)) return SpanReaderWriter_RequiredUInt16.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(UInt16?)) return SpanReaderWriter_OptionalUInt16.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(UInt32)) return SpanReaderWriter_RequiredUInt32.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(UInt32?)) return SpanReaderWriter_OptionalUInt32.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(UInt64)) return SpanReaderWriter_RequiredUInt64.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(UInt64?)) return SpanReaderWriter_OptionalUInt64.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
#if NET5_0_OR_GREATER
            if (typeof(T) == typeof(Half)) return SpanReaderWriter_RequiredHalf.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Half?)) return SpanReaderWriter_OptionalHalf.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
#endif
            if (typeof(T) == typeof(Single)) return SpanReaderWriter_RequiredSingle.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Single?)) return SpanReaderWriter_OptionalSingle.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Double)) return SpanReaderWriter_RequiredDouble.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Double?)) return SpanReaderWriter_OptionalDouble.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");

            if (typeof(T) == typeof(String)) return SpanReaderWriter_OptionalString.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
            if (typeof(T) == typeof(Octets)) return SpanReaderWriter_OptionalOctets.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");

            throw new NotImplementedException($"Unsupported type: {typeof(T).FullName}"); // todo remove this
            throw new NotSupportedException($"Unsupported type: {typeof(T).FullName}");
        }
    }
    public abstract class FieldDefnBase
    {
        public int ValueOffset { get; }
        public int ValueLength { get; }
        public int FlagsOffset { get; }
        protected FieldDefnBase(int valueOffset, int valueLength, int flagsOffset)
        {
            ValueOffset = valueOffset;
            ValueLength = valueLength;
            FlagsOffset = flagsOffset;
        }
    }
    public sealed class FieldDefn<T> : FieldDefnBase
    {
        private readonly SpanReaderWriter<T> _codec;
        private FieldDefn(int valueOffset, int valueLength, int flagsOffset, SpanReaderWriter<T> codec)
            : base(valueOffset, valueLength, flagsOffset)
        {
            _codec = codec;
        }
        public FieldDefn(int valueOffset, int valueLength, int flagsOffset)
            : this(valueOffset, valueLength, flagsOffset, CodecFactory.GetCodec<T>())
        {
        }
        public FieldDefn<T> WithValueOffset(int offset) => new FieldDefn<T>(offset, ValueLength, FlagsOffset, _codec);
        public T ReadFromSpan(ReadOnlySpan<byte> blockSpan)
        {
            return _codec.ReadFromSpan(blockSpan, ValueOffset, ValueLength, FlagsOffset);
        }
        public void WriteToSpan(Span<byte> blockSpan, T value)
        {
            _codec.WriteToSpan(blockSpan, ValueOffset, ValueLength, FlagsOffset, value);
        }
    }
    public sealed class BlockMap
    {
        public static bool Vacant(BitArray map, int position, int length)
        {
            for (int i = position; i < (position + length); i++)
            {
                if (map[i]) return false;
            }

            return true;
        }

        public static void Reserve(BitArray map, int position, int length)
        {
            for (int i = position; i < position + length; i++)
            {
                if (map[i]) throw new InvalidOperationException($"Cannot reserve map[{position}..{position + length - 1}] - map[{i}] is already reserved");
                map[i] = true;
            }
        }

        private readonly int _blockSize;
        private readonly BinaryMap _map;
        private readonly ImmutableArray<FieldDefnBase> _fields;
        private readonly ImmutableArray<string> _errors;

        public int BlockSize => _blockSize;
        public ImmutableArray<FieldDefnBase> Fields => _fields;
        public FieldDefnBase LastAdded => _fields[_fields.Length - 1];
        public ImmutableArray<string> Errors => _errors;


        private BlockMap(int blockSize, BinaryMap map, ImmutableArray<FieldDefnBase> fields, ImmutableArray<string> errors)
        {
            _blockSize = blockSize;
            _map = map;
            _fields = fields;
            _errors = errors;
        }

        private static readonly BlockMap _empty = new BlockMap(0, BinaryMap.Empty, ImmutableArray<FieldDefnBase>.Empty, ImmutableArray<string>.Empty);
        public static BlockMap Empty => _empty;

        public string? GetFirstError() => _errors.Length > 0 ? _errors[0] : null;

        public BlockMap AddError(string error)
        {
            return new BlockMap(_blockSize, _map, _fields, _errors.Add(error));
        }

        public BlockMap CheckDeclaredBlockSize(int declaredBlockSize)
        {
            if (declaredBlockSize >= _blockSize) return this;
            string error = $"Declared block size ({declaredBlockSize}) is less than compluted block size ({_blockSize}).";
            return new BlockMap(_blockSize, _map, _fields, _errors.Add(error));
        }

        public BlockMap AddValidationErrors()
        {
            var errors = new List<string>();
            var map = new BitArray(BlockSize);
            foreach (FieldDefnBase field in Fields)
            {
                // check value alignment
                if (field.ValueOffset % field.ValueLength != 0)
                    errors.Add($"Value incorrectly aligned (Offset={field.ValueOffset},Length={field.ValueLength})");

                // check memory overlaps
                if (Vacant(map, field.ValueOffset, field.ValueLength))
                {
                    Reserve(map, field.ValueOffset, field.ValueLength);
                }
                else
                {
                    errors.Add($"Value incorrectly mapped (Offset={field.ValueOffset},Length={field.ValueLength})");
                }

                // check flags byte
                if (field.FlagsOffset >= 0)
                {
                    // check memory overlaps
                    if (Vacant(map, field.FlagsOffset, 1))
                    {
                        Reserve(map, field.FlagsOffset, 1);
                    }
                    else
                    {
                        errors.Add($"Flags incorrectly mapped (Offset={field.FlagsOffset})");
                    }
                }
            }
            if (errors.Count == 0) return this;
            return new BlockMap(_blockSize, _map, _fields, _errors.AddRange(errors));
        }

        public bool IsValid(bool throwOnError = false)
        {
            string? reason = GetFirstError();
            if (reason is null)
                return true;
            if (throwOnError)
                throw new InvalidOperationException(reason);
            return false;
        }

        /// <summary>
        /// Valid fixed field sizes are: 8, 16, 32, 64, 128 and 256
        /// </summary>
        /// <param name="stringSize"></param>
        /// <returns></returns>
        private static bool IsValidFixedSize(int fixedSize)
        {
            return fixedSize switch
            {
                8 => true,
                16 => true,
                32 => true,
                64 => true,
                128 => true,
                256 => true,
                _ => false
            };
        }

        private static (string?, bool, int) GetFieldLength<T>(int? fixedSize = null)
        {
            // todo: Half, U/Int128

            // todo? enums

            if (typeof(T).IsValueType)
            {
                // todo check for Nullable<T>
                if (typeof(T) == typeof(byte?)) return (null, true, 1);
                if (typeof(T) == typeof(sbyte?)) return (null, true, 1);
                if (typeof(T) == typeof(bool?)) return (null, true, 1);

                if (typeof(T) == typeof(short?)) return (null, true, 2);
                if (typeof(T) == typeof(ushort?)) return (null, true, 2);
                if (typeof(T) == typeof(char?)) return (null, true, 2);

                if (typeof(T) == typeof(int?)) return (null, true, 4);
                if (typeof(T) == typeof(uint?)) return (null, true, 4);
                if (typeof(T) == typeof(float?)) return (null, true, 4);

                if (typeof(T) == typeof(long?)) return (null, true, 8);
                if (typeof(T) == typeof(ulong?)) return (null, true, 8);
                if (typeof(T) == typeof(double?)) return (null, true, 8);

                if (typeof(T) == typeof(Guid?)) return (null, true, 16);

                if (typeof(T) == typeof(byte)) return (null, false, 1);
                if (typeof(T) == typeof(sbyte)) return (null, false, 1);
                if (typeof(T) == typeof(bool)) return (null, false, 1);

                if (typeof(T) == typeof(short)) return (null, false, 2);
                if (typeof(T) == typeof(ushort)) return (null, false, 2);
                if (typeof(T) == typeof(char)) return (null, false, 2);

                if (typeof(T) == typeof(int)) return (null, false, 4);
                if (typeof(T) == typeof(uint)) return (null, false, 4);
                if (typeof(T) == typeof(float)) return (null, false, 4);

                if (typeof(T) == typeof(long)) return (null, false, 8);
                if (typeof(T) == typeof(ulong)) return (null, false, 8);
                if (typeof(T) == typeof(double)) return (null, false, 8);

                if (typeof(T) == typeof(Guid)) return (null, false, 16);
            }
            else
            {
                // check for reference types
                if (typeof(T) == typeof(string))
                {
                    if (fixedSize.HasValue && IsValidFixedSize(fixedSize.Value))
                    {
                        return (null, false, fixedSize.Value);
                    }
                    else
                        return (null, false, 64);
                }
                if (typeof(T) == typeof(Octets))
                {
                    if (fixedSize.HasValue && IsValidFixedSize(fixedSize.Value))
                    {
                        return (null, false, fixedSize.Value);
                    }
                    else
                        return (null, false, 64);
                }
            }

            return ($"Cannot determine length of type: {typeof(T).FullName}", false, 0);
        }

        public BlockMap AddField<T>(int? sizeInBytes = null)
        {
            (string? error, bool isNullable, int valueLength) = GetFieldLength<T>(sizeInBytes);

            if (error is not null)
            {
                return this.AddError(error);
            }

            BinaryMap newMap = _map;
            int flagsOffset = -1;
            if (isNullable)
            {
                // assign a field for the flags byte
                (newMap, int bitOffset) = newMap.AssignField(1 * 8);
                var bitsRemain = bitOffset % 8;
                if (bitsRemain != 0)
                {
                    return this.AddError($"Can't do bit offsets yet");
                }
                if (newMap.Sizes.BitsRemain != 0)
                {
                    return this.AddError($"Cannot build maps with bit remainders (yet)");
                }

                flagsOffset = bitOffset / 8;
            }

            // assign a field for the value
            int valueOffset;
            {
                (newMap, int bitOffset) = newMap.AssignField(valueLength * 8);
                var bitsRemain = bitOffset % 8;
                if (bitsRemain != 0)
                {
                    return this.AddError($"Can't do bit offsets yet");
                }
                if (newMap.Sizes.BitsRemain != 0)
                {
                    return this.AddError($"Cannot build maps with bit remainders (yet)");
                }

                valueOffset = bitOffset / 8;
            }

            var fieldDef = new FieldDefn<T>(valueOffset, valueLength, flagsOffset);
            var newFields = _fields.Add(fieldDef);
            return new BlockMap(newMap.Sizes.ByteCount, newMap, newFields, _errors);
        }
    }
}

