using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;

namespace DTOMaker.MemBlox2.Runtime;

public abstract class SpanReaderWriterBase
{
}

public abstract class SpanReaderWriter<T> : SpanReaderWriterBase
{
    // todo remove these 2 legacy methods
    //public T ReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset) => OnReadFromSpan(block.Span, valueOffset, valueLength, flagsOffset);
    //public void WriteTo(Memory<byte> block, int valueOffset, int valueLength, int flagsOffset, T value) => OnWriteToSpan(block.Span, valueOffset, valueLength, flagsOffset, value);

    // span-based methods
    protected abstract T OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset);
    protected abstract void OnWriteToSpan(Span<byte> block, int valueOffset, int valueLength, int flagsOffset, T value);

    public T ReadFromSpan(ReadOnlySpan<byte> source, int valueOffset, int valueLength, int flagsOffset) => OnReadFromSpan(source, valueOffset, valueLength, flagsOffset);
    public void WriteToSpan(Span<byte> block, int valueOffset, int valueLength, int flagsOffset, T value) => OnWriteToSpan(block, valueOffset, valueLength, flagsOffset, value);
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
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_Int32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int32 value)
    {
        //todo remove var blockSpan = block.Span;
        Codec_Int32_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalInt64 : SpanReaderWriter<Int64?>
{
    private static readonly SpanReaderWriter_OptionalInt64 _instance = new();
    public static SpanReaderWriter_OptionalInt64 Instance => _instance;
    protected sealed override Int64? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        //todo remove var blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Int64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int64? value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_Int64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Int64 value)
    {
        //todo remove var blockSpan = block.Span;
        Codec_Int64_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalUInt16 : SpanReaderWriter<UInt16?>
{
    private static readonly SpanReaderWriter_OptionalUInt16 _instance = new();
    public static SpanReaderWriter_OptionalUInt16 Instance => _instance;
    protected sealed override UInt16? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        //todo remove var blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_UInt16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt16? value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_UInt16_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt16 value)
    {
        //todo remove var blockSpan = block.Span;
        Codec_UInt16_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalUInt32 : SpanReaderWriter<UInt32?>
{
    private static readonly SpanReaderWriter_OptionalUInt32 _instance = new();
    public static SpanReaderWriter_OptionalUInt32 Instance => _instance;
    protected sealed override UInt32? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        //todo remove var blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_UInt32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt32? value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_UInt32_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt32 value)
    {
        //todo remove var blockSpan = block.Span;
        Codec_UInt32_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalUInt64 : SpanReaderWriter<UInt64?>
{
    private static readonly SpanReaderWriter_OptionalUInt64 _instance = new();
    public static SpanReaderWriter_OptionalUInt64 Instance => _instance;
    protected sealed override UInt64? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        //todo remove var blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_UInt64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt64? value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_UInt64_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, UInt64 value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Half_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Half? value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_Half_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Half value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Single_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Single? value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_Single_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Single value)
    {
        //todo remove var blockSpan = block.Span;
        Codec_Single_LE.WriteToSpan(blockSpan.Slice(valueOffset, valueLength), value);
    }
}
internal sealed class SpanReaderWriter_OptionalDouble : SpanReaderWriter<Double?>
{
    private static readonly SpanReaderWriter_OptionalDouble _instance = new();
    public static SpanReaderWriter_OptionalDouble Instance => _instance;
    protected sealed override Double? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        //todo remove var blockSpan = block.Span;
        if (blockSpan[flagsOffset] == 0) return null;
        return Codec_Double_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Double? value)
    {
        //todo remove var blockSpan = block.Span;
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
        //todo remove var blockSpan = block.Span;
        return Codec_Double_LE.ReadFromSpan(blockSpan.Slice(valueOffset, valueLength));
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Double value)
    {
        //todo remove var blockSpan = block.Span;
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
        return Codec_String_NE.ReadFromSpan(valueSpan);
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, String? value)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        Codec_String_NE.WriteToSpan(valueSpan, value);
    }
}
internal sealed class SpanReaderWriter_OptionalOctets : SpanReaderWriter<Octets?>
{
    private static readonly SpanReaderWriter_OptionalOctets _instance = new();
    public static SpanReaderWriter_OptionalOctets Instance => _instance;
    protected sealed override Octets? OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        return Codec_Octets_NE.ReadFromSpan(valueSpan);
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Octets? value)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        Codec_Octets_NE.WriteToSpan(valueSpan, value);
    }
}
internal sealed class SpanReaderWriter_PackableString : SpanReaderWriter<IPackable<String>>
{
    private static readonly SpanReaderWriter_PackableString _instance = new();
    public static SpanReaderWriter_PackableString Instance => _instance;
    protected sealed override IPackable<String> OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        return new PackableString(valueSpan);
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, IPackable<String> source)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        source.Memory.Span.CopyTo(valueSpan);
    }
}
internal sealed class SpanReaderWriter_PackableOctets : SpanReaderWriter<IPackable<Octets>>
{
    private static readonly SpanReaderWriter_PackableOctets _instance = new();
    public static SpanReaderWriter_PackableOctets Instance => _instance;
    protected sealed override IPackable<Octets> OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        return new PackableOctets(valueSpan);
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, IPackable<Octets> source)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        source.Memory.Span.CopyTo(valueSpan);
    }
}
public sealed class SpanReaderWriter_PackableEntity<TIntf, TImpl> : SpanReaderWriter<IPackable<TIntf>>
    where TIntf : class, IEntityBase
    where TImpl : TIntf, IBinarySerializable<TImpl>
{
    private static readonly SpanReaderWriter_PackableEntity<TIntf, TImpl> _instance = new();
    public static SpanReaderWriter_PackableEntity<TIntf, TImpl> Instance => _instance;
    protected sealed override IPackable<TIntf> OnReadFromSpan(ReadOnlySpan<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        return new PackableEntity<TIntf, TImpl>(valueSpan);
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, IPackable<TIntf> source)
    {
        var target = blockSpan.Slice(valueOffset, valueLength);
        source.Memory.Span.CopyTo(target);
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

            // check for IPackable<T>
            if (genericType == typeof(IPackable<>))
            {
                var innerType = outerType.GetGenericArguments()[0];
                if (innerType == typeof(String)) return SpanReaderWriter_PackableString.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
                if (innerType == typeof(Octets)) return SpanReaderWriter_PackableOctets.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");

                // check is derived from IEntityBase
                if (innerType.IsInterface && typeof(IEntityBase).IsAssignableFrom(innerType))
                {
                    return EntityBase.FindEntityCodec<T>() as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
                }

                throw new NotSupportedException($"Unsupported inner type for IPackable<>: {innerType.FullName}");
            }
        }

        throw new NotSupportedException($"Unsupported type: {typeof(T).FullName}");
    }
}
