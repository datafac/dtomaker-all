using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace DTOMaker.MemBlox2.Runtime;

public enum LayoutAlgoNotUsed
{
    /// <summary>
    /// Block size is always a power of 2.
    /// Fields are aligned by size, assigned from front.
    /// </summary>
    Binary,

    /// <summary>
    /// Below 1K, block size is a muliple of 64 bytes, otherwise a multiple of 1024 bytes.
    /// Fields are aligned by size, assigned from front.
    /// </summary>
    Block64,
}

public class FieldMap
{
    //private static readonly FieldMap _emptyBinary = new FieldMap(LayoutAlgo.Binary, -1, [new Bits64(0)], [], []);
    //private static readonly FieldMap _emptyBlock64 = new FieldMap(LayoutAlgo.Block64, -1, [new Bits64(0)], [], []);
    //public static FieldMap BinaryLayout => _emptyBinary;
    //public static FieldMap Block64Layout => _emptyBlock64;
    private static readonly FieldMap _empty = new FieldMap(-1, [], [], []);
    public static FieldMap Empty => _empty;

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsValidBlockSize(int blockSize)
    {
        if (blockSize < 0) return false;
        if (blockSize == 0) return true;
        if (blockSize > 8192) return false;
        return IsPowerOf2(blockSize);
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

    //private static (ImmutableArray<Bits64> mapBits, int blockSize) Grow(ImmutableArray<Bits64> mapBits, int blockSize, LayoutAlgo layout)
    //{
    //    // calc new block size
    //    int newBlockSize = layout switch
    //    {
    //        LayoutAlgo.Binary => blockSize * 2,
    //        LayoutAlgo.Block64 => blockSize < 1024 ? blockSize + 64 : blockSize + 1024,
    //        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, null)
    //    };

    //    // extend mapbits to match new block size
    //    int newMapBitsLength = ((newBlockSize - 1) / 64) + 1;
    //    int extendDiff = newMapBitsLength - mapBits.Length;
    //    if (extendDiff > 0)
    //        return (mapBits.AddRange(new Bits64[extendDiff]), newBlockSize);
    //    else
    //        return (mapBits, newBlockSize);
    //}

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
    /// <param name="fixedSize"></param>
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
        // todo? enums

        Type outerType = typeof(T);
        bool isNullable = false;
        Type innerType = outerType;

        if (outerType.IsGenericType && !outerType.IsGenericTypeDefinition)
        {
            Type genericType = outerType.GetGenericTypeDefinition();

            // check for IPackable<T>
            if (genericType == typeof(IPackable<>))
            {
                innerType = outerType.GetGenericArguments()[0];
                if (innerType == typeof(String)) return (null, false, 64);
                if (innerType == typeof(Octets)) return (null, false, 64);

                // check is derived from IEntityBase
                if (innerType.IsInterface && typeof(IEntityBase).IsAssignableFrom(innerType))
                {
                    return (null, false, 64);
                }

                return ($"Unsupported inner type for IPackable<>: {innerType.FullName}", false, 0);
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
#if NET5_0_OR_GREATER
            if (innerType == typeof(Half)) return (null, isNullable, 2);
#endif

            if (innerType == typeof(int)) return (null, isNullable, 4);
            if (innerType == typeof(uint)) return (null, isNullable, 4);
            if (innerType == typeof(float)) return (null, isNullable, 4);

            if (innerType == typeof(long)) return (null, isNullable, 8);
            if (innerType == typeof(ulong)) return (null, isNullable, 8);
            if (innerType == typeof(double)) return (null, isNullable, 8);

            if (innerType == typeof(Guid)) return (null, isNullable, 16);
            if (innerType == typeof(Decimal)) return (null, isNullable, 16);
#if NET7_0_OR_GREATER
            if (innerType == typeof(Int128)) return (null, isNullable, 16);
            if (innerType == typeof(UInt128)) return (null, isNullable, 16);
#endif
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

    //public LayoutAlgo Layout { get; }
    public int BlockSize { get; }
    public ImmutableArray<Bits64> MapBits { get; }
    public ImmutableArray<string> Errors { get; }
    public ImmutableArray<FieldDefnBase> Fields { get; }
    private FieldMap(int blockSize, ImmutableArray<Bits64> mapBits, ImmutableArray<string> errors, ImmutableArray<FieldDefnBase> fields)
    {
        //Layout = layout;
        BlockSize = blockSize;
        MapBits = mapBits;
        Errors = errors;
        Fields = fields;
    }

    public string? GetFirstError(string? registrationError)
    {
        // model errors
        if (registrationError is not null) return registrationError;

        // field map errors
        return Errors.Length > 0 ? Errors[0] : null;
    }

    public FieldDefnBase GetLastField() => Fields[Fields.Length - 1];

    public FieldMap AddError(string error)
    {
        return new FieldMap(BlockSize, MapBits, Errors.Add(error), Fields);
    }

    public FieldMap AddFieldDef(FieldDefnBase fieldDef)
    {
        return new FieldMap(BlockSize, MapBits, Errors, Fields.Add(fieldDef));
    }

    public FieldMap AllocateFieldBytes(string name, int length, out int foundOffset)
    {
        foundOffset = 0;
        if (BlockSize < 0) return this.AddError("Block not initialized! Call InitBlock() before adding fields.");
        if (length <= 0 || !IsPowerOf2(length)) return this.AddError($"Cannot add field '{name}' with invalid length: {length}");

        var newBlockSize = BlockSize;
        var newMapBits = MapBits;

        // find vacant
        int offset = 0;

        // algo1: for declared fixed size blocks
        if (!Find(newMapBits, newBlockSize, length, out offset))
        {
            foundOffset = 0;
            return this.AddError($"Cannot add field '{name}' ({length} bytes). Insufficient space in current block ({BlockSize} bytes)");
        }

        // algo2: for dynamic auto-grow blocks
        //while (!Find(newMapBits, newBlockSize, length, out offset))
        //{
        //    // grow map
        //    (newMapBits, newBlockSize) = Grow(newMapBits, newBlockSize, Layout);
        //
        //    if (newBlockSize > BlockSize)
        //    {
        //        foundOffset = 0;
        //        return this.AddError($"Required block size ({newBlockSize} bytes) is greater than {BlockSize} bytes.");
        //    }
        //}

        // reserve
        newMapBits = Take(newMapBits, offset, length);
        foundOffset = offset;

        return new FieldMap(BlockSize, newMapBits, Errors, Fields);
    }

    public FieldMap InitBlock(int actualBlockSize, int modelBlockSize)
    {
        if (actualBlockSize < 0)
        {
            return this.AddError($"Block size ({actualBlockSize}) cannot be negative.");
        }

        if (actualBlockSize != modelBlockSize)
        {
            return this.AddError($"Block size ({actualBlockSize}) != model block size ({modelBlockSize}).");
        }

        // create mapbits array to match block size
        int mapBitsLength = ((actualBlockSize - 1) / 64) + 1;
        ImmutableArray<Bits64> mapBits = ImmutableArray.Create<Bits64>(new Bits64[mapBitsLength]);

        return new FieldMap(actualBlockSize, mapBits, Errors, Fields);
    }

    public FieldMap InitBlock<TBlock>(int modelBlockSize) where TBlock : struct, IMemBlock
    {
#if NET5_0_OR_GREATER
        int actualBlockSize = TBlock.BlockTypeSize();
#else
        IMemBlock temp = new TBlock();
        int actualBlockSize = temp.BlockSize;
#endif
        return this.InitBlock(actualBlockSize, modelBlockSize);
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
