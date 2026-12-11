using DataFac.Memory;
using System;
using System.Text;

namespace DTOMaker.Runtime;

public abstract class SpanReaderWriter<T>
{
    protected abstract T OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset);
    public T ReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset) => OnReadFrom(block, valueOffset, valueLength, flagsOffset);
    protected abstract void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, T value);
    public void WriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, T value) => OnWriteToSpan(blockSpan, valueOffset, valueLength, flagsOffset, value);
}
internal sealed class SpanReaderWriter_OptionalBoolean : SpanReaderWriter<Boolean?>
{
    private static readonly SpanReaderWriter_OptionalBoolean _instance = new();
    public static SpanReaderWriter_OptionalBoolean Instance => _instance;
    protected sealed override Boolean? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return block.Span[flagsOffset] == 0 ? null : (block.Span[valueOffset] != 0);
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
    protected sealed override Boolean OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return (block.Span[valueOffset] != 0);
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
    protected sealed override Byte? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return block.Span[flagsOffset] == 0 ? null : (Byte)block.Span[valueOffset];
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
    protected sealed override Byte OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return (Byte)block.Span[valueOffset];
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
    protected sealed override SByte? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return block.Span[flagsOffset] == 0 ? null : (SByte)block.Span[valueOffset];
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
    protected sealed override SByte OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return (SByte)block.Span[valueOffset];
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
    protected sealed override Int16? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_Int16_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Int16 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_Int16_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Int32? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_Int32_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Int32 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_Int32_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Int64? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_Int64_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Int64 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_Int64_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override UInt16? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_UInt16_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override UInt16 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_UInt16_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override UInt32? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_UInt32_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override UInt32 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_UInt32_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override UInt64? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_UInt64_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override UInt64 OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_UInt64_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Half? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_Half_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Half OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_Half_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Single? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_Single_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Single OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_Single_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Double? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        if (block.Span[flagsOffset] == 0) return null;
        return Codec_Double_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override Double OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        return Codec_Double_LE.ReadFromSpan(block.Span.Slice(valueOffset, valueLength));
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
    protected sealed override String? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Slice(valueOffset, valueLength);
        int length = (int)valueSpan.Span[0] - 1;
        if (length == -1) return null;
        if (length == 0) return string.Empty;
#if NET5_0_OR_GREATER
        return Encoding.UTF8.GetString(valueSpan.Span.Slice(1, length));
#else
        return Encoding.UTF8.GetString(valueSpan.Slice(1, length).ToArray()); // required alloc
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
    protected sealed override Octets? OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Slice(valueOffset, valueLength);
        int length = (int)valueSpan.Span[0] - 1;
        if (length == -1) return null;
        if (length == 0) return Octets.Empty;
        return Octets.Wrap(valueSpan.Slice(1, length));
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
internal sealed class SpanReaderWriter_PackableString : SpanReaderWriter<Packable<String>>
{
    private static readonly SpanReaderWriter_PackableString _instance = new();
    public static SpanReaderWriter_PackableString Instance => _instance;
    protected sealed override Packable<String> OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Slice(valueOffset, valueLength);
        return new Packable<string>(valueSpan);
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Packable<String> value)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        value.Memory.Span.CopyTo(valueSpan);
    }
}
internal sealed class SpanReaderWriter_PackableOctets : SpanReaderWriter<Packable<Octets>>
{
    private static readonly SpanReaderWriter_PackableOctets _instance = new();
    public static SpanReaderWriter_PackableOctets Instance => _instance;
    protected sealed override Packable<Octets> OnReadFrom(ReadOnlyMemory<byte> block, int valueOffset, int valueLength, int flagsOffset)
    {
        var valueSpan = block.Slice(valueOffset, valueLength);
        return new Packable<Octets>(valueSpan);
    }

    protected sealed override void OnWriteToSpan(Span<byte> blockSpan, int valueOffset, int valueLength, int flagsOffset, Packable<Octets> value)
    {
        var valueSpan = blockSpan.Slice(valueOffset, valueLength);
        value.Memory.Span.CopyTo(valueSpan);
    }
}
public static class CodecFactory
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

        if (typeof(T) == typeof(Packable<String>)) return SpanReaderWriter_PackableString.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");
        if (typeof(T) == typeof(Packable<Octets>)) return SpanReaderWriter_PackableOctets.Instance as SpanReaderWriter<T> ?? throw new InvalidCastException($"Unsupported type: {typeof(T).FullName}");

        throw new NotSupportedException($"Unsupported type: {typeof(T).FullName}");
    }
}
