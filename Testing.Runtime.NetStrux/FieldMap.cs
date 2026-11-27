using DataFac.Memory;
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
        public int FlagsOffset { get; }
        protected FieldDefnBase(string name, int valueOffset, int valueLength, int flagsOffset)
        {
            Name = name;
            ValueOffset = valueOffset;
            ValueLength = valueLength;
            FlagsOffset = flagsOffset;
        }
    }
    public sealed class FieldDefn<T> : FieldDefnBase
    {
        private readonly SpanReaderWriter<T> _codec;
        private FieldDefn(string name, int valueOffset, int valueLength, int flagsOffset, SpanReaderWriter<T> codec)
            : base(name, valueOffset, valueLength, flagsOffset)
        {
            _codec = codec;
        }
        public FieldDefn(string name, int valueOffset, int valueLength, int flagsOffset)
            : this(name, valueOffset, valueLength, flagsOffset, CodecFactory.GetCodec<T>())
        {
        }
        public FieldDefn<T> WithValueOffset(int offset) => new FieldDefn<T>(Name, offset, ValueLength, FlagsOffset, _codec);
        public T ReadFromSpan(ReadOnlySpan<byte> blockSpan)
        {
            return _codec.ReadFromSpan(blockSpan, ValueOffset, ValueLength, FlagsOffset);
        }
        public void WriteToSpan(Span<byte> blockSpan, T value)
        {
            _codec.WriteToSpan(blockSpan, ValueOffset, ValueLength, FlagsOffset, value);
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
            if (length <= 0 || length > 64 || !IsPowerOf2(length))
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

            var fieldDef = new FieldDefn<T>(name, valueOffset, valueLength, flagsOffset);
            return newMap.AddFieldDef(fieldDef);
        }

    }
}
