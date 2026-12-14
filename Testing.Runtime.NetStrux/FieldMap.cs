using DataFac.Memory;
using DTOMaker.Models;
using System;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace DTOMaker.Runtime.NetStrux
{
    public enum LayoutAlgo
    {
        Binary, // block size is power of 2, expand *2, alignment by size, first available from front
        Block64, // block size is N * 64, expand +64, alignment by size, first exact fit from front
    }
    public abstract class FieldDefnBase
    {
        public string Name { get; }
        public int ValueOffset { get; }
        public int ValueLength { get; }
        public bool IsNullable { get; }
        public int FlagsOffset { get; }
        protected FieldDefnBase(string name, int valueOffset, int valueLength, bool isNullable, int flagsOffset)
        {
            Name = name;
            ValueOffset = valueOffset;
            ValueLength = valueLength;
            IsNullable = isNullable;
            FlagsOffset = flagsOffset;
        }
    }
    public sealed class FieldDefn<T> : FieldDefnBase
    {
        private readonly SpanReaderWriter<T>? _codecqqq;
        private FieldDefn(string name, int valueOffset, int valueLength, bool isNullable, int flagsOffset, SpanReaderWriter<T>? codec)
            : base(name, valueOffset, valueLength, isNullable, flagsOffset)
        {
            _codecqqq = codec;
        }
        public FieldDefn(string name, int valueOffset, int valueLength, bool isNullable, int flagsOffset)
            : this(name, valueOffset, valueLength, isNullable, flagsOffset, CodecFactory.GetCodec<T>())
        {
        }
        public FieldDefn<T> WithValueOffset(int offset) => new FieldDefn<T>(Name, offset, ValueLength, IsNullable, FlagsOffset, _codecqqq);
        public T ReadFrom(ReadOnlyMemory<byte> block)
        {
            if (_codecqqq is null) throw new InvalidOperationException($"No codec found for type '{typeof(T).FullName}'"); // todo remove _codec
            return _codecqqq.ReadFrom(block, ValueOffset, ValueLength, FlagsOffset);
        }
        public void WriteTo(Memory<byte> block, T value)
        {
            if (_codecqqq is null) throw new InvalidOperationException($"No codec found for type '{typeof(T).FullName}'"); // todo remove _codec
            _codecqqq.WriteTo(block, ValueOffset, ValueLength, FlagsOffset, value);
        }
    }

    public class FieldMap
    {
        private static readonly FieldMap _emptyBinary = new FieldMap(LayoutAlgo.Binary, 1, [new Bits64(0)], [], []);
        private static readonly FieldMap _emptyBlock64 = new FieldMap(LayoutAlgo.Block64, 64, [new Bits64(0)], [], []);
        public static FieldMap BinaryLayout => _emptyBinary;
        public static FieldMap Block64Layout => _emptyBlock64;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int PowerOf2(byte x)
        {
            return 1 << x;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPowerOf2(int x)
        {
            if (x <= 0) return false;
            int index = 0;
            int value = 1;

            while (index < 31 && value < x)
            {
                value = value * 2;
                index++;
            }

            return x == value;
        }

        private static bool GetBit(ImmutableArray<Bits64> mapBits, int offset)
        {
            int group = offset >> 6;
            int index = offset & 0x3F;
            return mapBits[group].GetBit(index);
        }

        private static bool Find(ImmutableArray<Bits64> mapBits, int blockSize, int length, out int available)
        {
            for (int offset = 0; (offset + length) <= blockSize; offset += length)
            {
                bool occupied = false;
                for (int inner = 0; inner < length; inner++)
                {
                    int index = offset + inner;
                    occupied = occupied || GetBit(mapBits, index);
                }
                if (!occupied)
                {
                    available = offset;
                    return true;
                }
            }
            available = -1;
            return false;
        }

        private static (ImmutableArray<Bits64> mapBits, int blockSize) Grow(ImmutableArray<Bits64> mapBits, int blockSize, LayoutAlgo layout)
        {
            // calc new block size
            int newBlockSize = layout switch
            {
                LayoutAlgo.Binary => blockSize * 2,
                LayoutAlgo.Block64 => blockSize switch
                {
                    < 1024 => blockSize + 64,
                    < 4096 => blockSize + 256,
                    _ => blockSize + 1024,
                },
                _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, null)
            };

            // extend mapbits to match new block size
            int newMapBitsLength = ((newBlockSize - 1) / 64) + 1;
            int extendDiff = newMapBitsLength - mapBits.Length;
            if (extendDiff > 0)
                return (mapBits.AddRange(new Bits64[extendDiff]), newBlockSize);
            else
                return (mapBits, newBlockSize);
        }

        private static ImmutableArray<Bits64> Take(ImmutableArray<Bits64> mapBits, int start, int length)
        {
            var builder = mapBits.ToBuilder();
            for (int i = 0; i < length; i++)
            {
                int offset = start + i;
                int group = offset >> 6;
                int index = offset & 0x3F;
                var oldBits = builder[group];
                var newBits = oldBits.SetBit(index, true);
                builder[group] = newBits;
            }
            return builder.ToImmutable();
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
            // todo: Half, U/Int128, Decimal

            // todo? enums

            Type outerType = typeof(T);
            bool isNullable = false;
            Type innerType = outerType;

            if (outerType.IsGenericType && !outerType.IsGenericTypeDefinition)
            {
                Type genericType = outerType.GetGenericTypeDefinition();

                // check for IPackable2<T>
                if (genericType == typeof(IPackable2<>))
                {
                    innerType = outerType.GetGenericArguments()[0];
                    if (innerType == typeof(String)) return (null, false, 64);
                    if (innerType == typeof(Octets)) return (null, false, 64);

                    // check is derived from IEntityBase
                    if (innerType.IsInterface && typeof(IEntityBase).IsAssignableFrom(innerType))
                    {
                        return (null, false, 64);
                    }

                    return ($"Unsupported inner type for IPackable2<>: {innerType.FullName}", false, 0);
                }

                // check for Nullable<T>
                if (genericType == typeof(Nullable<>))
                {
                    isNullable = true;
                    innerType = outerType.GetGenericArguments()[0];
                }
            }

            if (innerType.IsValueType)
            {
                if (innerType == typeof(byte)) return (null, isNullable, 1);
                if (innerType == typeof(sbyte)) return (null, isNullable, 1);
                if (innerType == typeof(bool)) return (null, isNullable, 1);

                if (innerType == typeof(short)) return (null, isNullable, 2);
                if (innerType == typeof(ushort)) return (null, isNullable, 2);
                if (innerType == typeof(char)) return (null, isNullable, 2);

                if (innerType == typeof(int)) return (null, isNullable, 4);
                if (innerType == typeof(uint)) return (null, isNullable, 4);
                if (innerType == typeof(float)) return (null, isNullable, 4);

                if (innerType == typeof(long)) return (null, isNullable, 8);
                if (innerType == typeof(ulong)) return (null, isNullable, 8);
                if (innerType == typeof(double)) return (null, isNullable, 8);

                if (innerType == typeof(Guid)) return (null, isNullable, 16);
            }
            else
            {
                // check for reference types
                if (innerType == typeof(string))
                {
                    if (fixedSize.HasValue && IsValidFixedSize(fixedSize.Value))
                    {
                        return (null, false, fixedSize.Value);
                    }
                    else
                        return (null, false, 64);
                }
                if (innerType == typeof(Octets))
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

        public LayoutAlgo Layout { get; }
        public int BlockSize { get; }
        public ImmutableArray<Bits64> MapBits { get; }
        public ImmutableArray<string> Errors { get; }
        public ImmutableArray<FieldDefnBase> Fields { get; }
        private FieldMap(LayoutAlgo layout, int blockSize, ImmutableArray<Bits64> mapBits, ImmutableArray<string> errors, ImmutableArray<FieldDefnBase> fields)
        {
            Layout = layout;
            BlockSize = blockSize;
            MapBits = mapBits;
            Errors = errors;
            Fields = fields;
        }

        public string? GetFirstError() => Errors.Length > 0 ? Errors[0] : null;

        public FieldDefnBase GetLastField() => Fields[Fields.Length - 1];

        public FieldMap AddError(string error)
        {
            return new FieldMap(Layout, BlockSize, MapBits, Errors.Add(error), Fields);
        }

        public FieldMap AddFieldDef(FieldDefnBase fieldDef)
        {
            return new FieldMap(Layout, BlockSize, MapBits, Errors, Fields.Add(fieldDef));
        }

        public FieldMap AllocateFieldBytes(string name, int length, out int foundOffset)
        {
            if (length <= 0 || !IsPowerOf2(length))
            {
                foundOffset = 0;
                return this.AddError($"Cannot add field '{name}' with invalid length: {length}");
            }

            var newBlockSize = BlockSize;
            var newMapBits = MapBits;

            // find vacant
            int offset = 0;
            while (!Find(newMapBits, newBlockSize, length, out offset))
            {
                // grow map
                (newMapBits, newBlockSize) = Grow(newMapBits, newBlockSize, Layout);
            }

            // reserve
            newMapBits = Take(newMapBits, offset, length);
            foundOffset = offset;

            return new FieldMap(Layout, newBlockSize, newMapBits, Errors, Fields);
        }

        public FieldMap AddField<T>(string name, int? sizeInBytes = null)
        {
            (string? error, bool isNullable, int valueLength) = GetFieldLength<T>(sizeInBytes);

            if (error is not null)
            {
                return this.AddError(error);
            }

            int valueOffset;
            int flagsOffset = 0;

            var newMap = this.AllocateFieldBytes($"{name}.Value", valueLength, out valueOffset);

            if (isNullable)
            {
                newMap = newMap.AllocateFieldBytes($"{name}.HasValue", 1, out flagsOffset);
            }

            var fieldDef = new FieldDefn<T>(name, valueOffset, valueLength, isNullable, flagsOffset);
            return newMap.AddFieldDef(fieldDef);
        }

    }
}
