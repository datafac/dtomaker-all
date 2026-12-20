using System;

namespace DTOMaker.Runtime;

public sealed class PackableString : PackableBase<string>
{
    private readonly string? _value;
    protected override string? OnGetValue() => _value;

    public PackableString(ReadOnlyMemory<byte> memory) : base(false, true, memory) => _value = null;
    public PackableString(ReadOnlySpan<byte> span) : base(false, true, span) => _value = null;
    public PackableString(string? value) : base(true, false, ReadOnlyMemory<byte>.Empty) => _value = value;
    private PackableString(bool hasValue, bool isPacked, string? value, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _value = value;
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_value is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(_value, target);
        return (false, embedded, compressed);
    }

    protected override IPackable<string> OnNewPacked(ReadOnlyMemory<byte> memory) => new PackableString(true, true, _value, memory);
    protected override IPackable<string> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        if (valueIsNull) return new PackableString(true, true, null, _memory);
#if NET5_0_OR_GREATER
        string value = System.Text.Encoding.UTF8.GetString(data.Span);
#else
        string value = System.Text.Encoding.UTF8.GetString(data.ToArray()); // required alloc
#endif
        return new PackableString(true, true, value, _memory);
    }
}
