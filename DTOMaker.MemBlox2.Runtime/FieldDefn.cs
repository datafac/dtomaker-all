using System;

namespace DTOMaker.MemBlox2.Runtime;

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
    //public T ReadFrom(ReadOnlyMemory<byte> source)
    //{
    //    return _codec.ReadFrom(source, ValueOffset, ValueLength, FlagsOffset);
    //}
    public T ReadFromSpan(ReadOnlySpan<byte> source)
    {
        return _codec.ReadFromSpan(source, ValueOffset, ValueLength, FlagsOffset);
    }
    //public void WriteTo(Memory<byte> target, T value)
    //{
    //    _codec.WriteTo(target, ValueOffset, ValueLength, FlagsOffset, value);
    //}
    public void WriteToSpan(Span<byte> target, T value)
    {
        _codec.WriteToSpan(target, ValueOffset, ValueLength, FlagsOffset, value);
    }
}
