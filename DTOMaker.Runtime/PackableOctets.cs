using DataFac.Memory;
using System;

namespace DTOMaker.Runtime;

public sealed class PackableOctets : PackableBase<Octets>
{
    private readonly Octets? _value;
    protected override Octets? OnGetValue() => _value;

    public PackableOctets(ReadOnlyMemory<byte> memory) : base(false, true, memory) => _value = null;
    public PackableOctets(ReadOnlySpan<byte> memory) : base(false, true, memory) => _value = null;
    public PackableOctets(Octets? value) : base(true, false, ReadOnlyMemory<byte>.Empty) => _value = value;
    private PackableOctets(bool hasValue, bool isPacked, Octets? value, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _value = value;
    protected override IPackable<Octets> OnNewPacked(ReadOnlyMemory<byte> memory) => new PackableOctets(true, true, _value, memory);
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_value is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_value.AsMemory(), target);
        return (false, embedded, compressed);
    }
    protected override IPackable<Octets> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        return valueIsNull
            ? new PackableOctets(true, true, null, _memory)
            : new PackableOctets(true, true, Octets.Wrap(data), _memory);
    }
}
