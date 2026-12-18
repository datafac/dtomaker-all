using DataFac.Memory;
using DTOMaker.Models;
using System;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace DTOMaker.Runtime.NetStrux;

public abstract class SpanReaderWriterBase
{

}
public abstract class SpanReaderWriter<T> : SpanReaderWriterBase
{
    protected abstract T OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset);
    public T ReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset) => OnReadFrom(block, valueOffset, valueLength, flagsOffset);
    protected abstract void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, T value);
    public void WriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, T value) => OnWriteTo(block, valueOffset, valueLength, flagsOffset, value);
}
internal sealed class SpanReaderWriter_OptionalSByte : SpanReaderWriter<SByte?>
{
    private static readonly SpanReaderWriter_OptionalSByte _instance = new();
    public static SpanReaderWriter_OptionalSByte Instance => _instance;
    protected sealed override SByte? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return blockSpan[flagsOffset] == 0 ? null : (SByte)blockSpan[valueOffset];
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, SByte? value)
    {
        Span<byte> blockSpan = block.Span;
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
    protected sealed override SByte OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return (SByte)blockSpan[valueOffset];
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, SByte value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[valueOffset] = (byte)value;
    }
}
internal sealed class SpanReaderWriter_OptionalBoolean : SpanReaderWriter<Boolean?>
{
    private static readonly SpanReaderWriter_OptionalBoolean _instance = new();
    public static SpanReaderWriter_OptionalBoolean Instance => _instance;
    protected sealed override Boolean? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return blockSpan[flagsOffset] == 0 ? null : (blockSpan[valueOffset] != 0);
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Boolean? value)
    {
        Span<byte> blockSpan = block.Span;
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
    protected sealed override Boolean OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return (blockSpan[valueOffset] != 0);
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Boolean value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[valueOffset] = value ? (byte)1 : (byte)0;
    }
}
internal sealed class SpanReaderWriter_OptionalByte : SpanReaderWriter<Byte?>
{
    private static readonly SpanReaderWriter_OptionalByte _instance = new();
    public static SpanReaderWriter_OptionalByte Instance => _instance;
    protected sealed override Byte? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return blockSpan[flagsOffset] == 0 ? null : (Byte)blockSpan[valueOffset];
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Byte? value)
    {
        Span<byte> blockSpan = block.Span;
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
    protected sealed override Byte OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return (Byte)blockSpan[valueOffset];
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Byte value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[valueOffset] = (byte)value;
    }
}
internal sealed class SpanReaderWriter_OptionalInt16 : SpanReaderWriter<Int16?>
{
    private static readonly SpanReaderWriter_OptionalInt16 _instance = new();
    public static SpanReaderWriter_OptionalInt16 Instance => _instance;
    protected sealed override Int16? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Int16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Int16? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_Int16_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredInt16 : SpanReaderWriter<Int16>
{
    private static readonly SpanReaderWriter_RequiredInt16 _instance = new();
    public static SpanReaderWriter_RequiredInt16 Instance => _instance;
    protected sealed override Int16 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_Int16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Int16 value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_Int16_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalInt32 : SpanReaderWriter<Int32?>
{
    private static readonly SpanReaderWriter_OptionalInt32 _instance = new();
    public static SpanReaderWriter_OptionalInt32 Instance => _instance;
    protected sealed override Int32? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Int32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Int32? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_Int32_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredInt32 : SpanReaderWriter<Int32>
{
    private static readonly SpanReaderWriter_RequiredInt32 _instance = new();
    public static SpanReaderWriter_RequiredInt32 Instance => _instance;
    protected sealed override Int32 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_Int32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Int32 value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_Int32_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalInt64 : SpanReaderWriter<Int64?>
{
    private static readonly SpanReaderWriter_OptionalInt64 _instance = new();
    public static SpanReaderWriter_OptionalInt64 Instance => _instance;
    protected sealed override Int64? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Int64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Int64? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_Int64_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredInt64 : SpanReaderWriter<Int64>
{
    private static readonly SpanReaderWriter_RequiredInt64 _instance = new();
    public static SpanReaderWriter_RequiredInt64 Instance => _instance;
    protected sealed override Int64 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_Int64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Int64 value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_Int64_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalUInt16 : SpanReaderWriter<UInt16?>
{
    private static readonly SpanReaderWriter_OptionalUInt16 _instance = new();
    public static SpanReaderWriter_OptionalUInt16 Instance => _instance;
    protected sealed override UInt16? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_UInt16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, UInt16? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_UInt16_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredUInt16 : SpanReaderWriter<UInt16>
{
    private static readonly SpanReaderWriter_RequiredUInt16 _instance = new();
    public static SpanReaderWriter_RequiredUInt16 Instance => _instance;
    protected sealed override UInt16 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_UInt16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, UInt16 value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_UInt16_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalUInt32 : SpanReaderWriter<UInt32?>
{
    private static readonly SpanReaderWriter_OptionalUInt32 _instance = new();
    public static SpanReaderWriter_OptionalUInt32 Instance => _instance;
    protected sealed override UInt32? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_UInt32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, UInt32? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_UInt32_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredUInt32 : SpanReaderWriter<UInt32>
{
    private static readonly SpanReaderWriter_RequiredUInt32 _instance = new();
    public static SpanReaderWriter_RequiredUInt32 Instance => _instance;
    protected sealed override UInt32 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_UInt32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, UInt32 value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_UInt32_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalUInt64 : SpanReaderWriter<UInt64?>
{
    private static readonly SpanReaderWriter_OptionalUInt64 _instance = new();
    public static SpanReaderWriter_OptionalUInt64 Instance => _instance;
    protected sealed override UInt64? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_UInt64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, UInt64? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_UInt64_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredUInt64 : SpanReaderWriter<UInt64>
{
    private static readonly SpanReaderWriter_RequiredUInt64 _instance = new();
    public static SpanReaderWriter_RequiredUInt64 Instance => _instance;
    protected sealed override UInt64 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_UInt64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, UInt64 value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_UInt64_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
#if NET5_0_OR_GREATER
internal sealed class SpanReaderWriter_OptionalHalf : SpanReaderWriter<Half?>
{
    private static readonly SpanReaderWriter_OptionalHalf _instance = new();
    public static SpanReaderWriter_OptionalHalf Instance => _instance;
    protected sealed override Half? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Half_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Half? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_Half_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredHalf : SpanReaderWriter<Half>
{
    private static readonly SpanReaderWriter_RequiredHalf _instance = new();
    public static SpanReaderWriter_RequiredHalf Instance => _instance;
    protected sealed override Half OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_Half_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Half value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_Half_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
#endif
internal sealed class SpanReaderWriter_OptionalSingle : SpanReaderWriter<Single?>
{
    private static readonly SpanReaderWriter_OptionalSingle _instance = new();
    public static SpanReaderWriter_OptionalSingle Instance => _instance;
    protected sealed override Single? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Single_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Single? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_Single_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredSingle : SpanReaderWriter<Single>
{
    private static readonly SpanReaderWriter_RequiredSingle _instance = new();
    public static SpanReaderWriter_RequiredSingle Instance => _instance;
    protected sealed override Single OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_Single_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Single value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_Single_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalDouble : SpanReaderWriter<Double?>
{
    private static readonly SpanReaderWriter_OptionalDouble _instance = new();
    public static SpanReaderWriter_OptionalDouble Instance => _instance;
    protected sealed override Double? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Double_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Double? value)
    {
        Span<byte> blockSpan = block.Span;
        blockSpan[flagsOffset] = value.HasValue ? (byte)1 : (byte)0;
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        if (value.HasValue) Codec_Double_LE.WriteToSpan(valueSpan, value.Value); else valueSpan.Clear();
    }
}
internal sealed class SpanReaderWriter_RequiredDouble : SpanReaderWriter<Double>
{
    private static readonly SpanReaderWriter_RequiredDouble _instance = new();
    public static SpanReaderWriter_RequiredDouble Instance => _instance;
    protected sealed override Double OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        ReadOnlySpan<byte> blockSpan = block.Span;
        return Codec_Double_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Double value)
    {
        Span<byte> blockSpan = block.Span;
        Codec_Double_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalString : SpanReaderWriter<String?>
{
    private static readonly SpanReaderWriter_OptionalString _instance = new();
    public static SpanReaderWriter_OptionalString Instance => _instance;
    protected sealed override String? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Span.Slice(valueOffset, valueLength);
        return Codec_String_NE.ReadFromSpan(valueSpan);
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, String? value)
    {
        var valueSpan = block.Span.Slice(valueOffset, valueLength);
        Codec_String_NE.WriteToSpan(valueSpan, value);
    }
}
internal sealed class SpanReaderWriter_OptionalOctets : SpanReaderWriter<Octets?>
{
    private static readonly SpanReaderWriter_OptionalOctets _instance = new();
    public static SpanReaderWriter_OptionalOctets Instance => _instance;
    protected sealed override Octets? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Span.Slice(valueOffset, valueLength);
        return Codec_Octets_NE.ReadFromSpan(valueSpan);
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, Octets? value)
    {
        var valueSpan = block.Span.Slice(valueOffset, valueLength);
        Codec_Octets_NE.WriteToSpan(valueSpan, value);
    }
}
internal sealed class SpanReaderWriter_PackableString : SpanReaderWriter<IPackable2<String>>
{
    private static readonly SpanReaderWriter_PackableString _instance = new();
    public static SpanReaderWriter_PackableString Instance => _instance;
    protected sealed override IPackable2<String> OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Slice(valueOffset, valueLength);
        return new Packable2String(valueSpan);
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, IPackable2<String> source)
    {
        var target = block.Slice(valueOffset, valueLength);
        source.Memory.CopyTo(target);
    }
}
internal sealed class SpanReaderWriter_PackableOctets : SpanReaderWriter<IPackable2<Octets>>
{
    private static readonly SpanReaderWriter_PackableOctets _instance = new();
    public static SpanReaderWriter_PackableOctets Instance => _instance;
    protected sealed override IPackable2<Octets> OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Slice(valueOffset, valueLength);
        return new Packable2Octets(valueSpan);
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, IPackable2<Octets> source)
    {
        var target = block.Slice(valueOffset, valueLength);
        source.Memory.CopyTo(target);
    }
}
public sealed class SpanReaderWriter_PackableEntity<TIntf, TImpl> : SpanReaderWriter<IPackable2<TIntf>>
    where TIntf : class, IEntityBase
    where TImpl : TIntf, IBinarySerializable<TImpl>
{
    private static readonly SpanReaderWriter_PackableEntity<TIntf, TImpl> _instance = new();
    public static SpanReaderWriter_PackableEntity<TIntf, TImpl> Instance => _instance;
    protected sealed override IPackable2<TIntf> OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Slice(valueOffset, valueLength);
        return new Packable2Entity<TIntf, TImpl>(valueSpan);
    }

    protected sealed override void OnWriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, IPackable2<TIntf> source)
    {
        var target = block.Slice(valueOffset, valueLength);
        source.Memory.CopyTo(target);
    }
}

public static class CodecFactory
{
    public static SpanReaderWriter<T> GetCodec<T>()
    {
        // todo: Guid, Decimal, Int128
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

        var outerType = typeof(T);
        if (outerType.IsGenericType && !outerType.IsGenericTypeDefinition)
        {
            Type genericType = outerType.GetGenericTypeDefinition();

            // check for IPackable2<T>
            if (genericType == typeof(IPackable2<>))
            {
                var innerType = outerType.GetGenericArguments()[0];
                if (innerType == typeof(String)) return SpanReaderWriter_PackableString.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
                if (innerType == typeof(Octets)) return SpanReaderWriter_PackableOctets.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");

                // check is derived from IEntityBase
                if (innerType.IsInterface && typeof(IEntityBase).IsAssignableFrom(innerType))
                {
                    return EntityBase.FindEntityCodec<T>() as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
                }

                throw new NotSupportedException($"Unsupported inner type for IPackable2<>: {innerType.FullName}");
            }
        }

        throw new NotSupportedException($"Unsupported type: {typeof(T).FullName}");
    }
}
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
    private readonly SpanReaderWriter<T> _codec;
    private FieldDefn(string name, int valueOffset, int valueLength, bool isNullable, int flagsOffset, SpanReaderWriter<T> codec)
        : base(name, valueOffset, valueLength, isNullable, flagsOffset)
    {
        _codec = codec;
    }
    public FieldDefn(string name, int valueOffset, int valueLength, bool isNullable, int flagsOffset)
        : this(name, valueOffset, valueLength, isNullable, flagsOffset, CodecFactory.GetCodec<T>())
    {
    }
    public FieldDefn<T> WithValueOffset(int offset) => new FieldDefn<T>(Name, offset, ValueLength, IsNullable, FlagsOffset, _codec);
    public T ReadFrom(ReadOnlyMemory<byte> block)
    {
        if (_codec is null) throw new InvalidOperationException($"No codec found for type '{typeof(T).FullName}'"); // todo remove _codec
        return _codec.ReadFrom(block, ValueOffset, ValueLength, FlagsOffset);
    }
    public void WriteTo(Memory<byte> block, T value)
    {
        if (_codec is null) throw new InvalidOperationException($"No codec found for type '{typeof(T).FullName}'"); // todo remove _codec
        _codec.WriteTo(block, ValueOffset, ValueLength, FlagsOffset, value);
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

    public string? GetFirstError(string? registrationError)
    {
        if (registrationError is not null) return registrationError;
        return Errors.Length > 0 ? Errors[0] : null;
    }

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
