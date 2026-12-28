using DataFac.Memory;
using System;

namespace DTOMaker.Runtime;

public sealed class PackableOctets : PackableBase<Octets>, IEquatable<PackableOctets>
{
    private readonly Octets? _value;
    protected override Octets? OnGetValue() => _value;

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

    public bool Equals(PackableOctets? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (this.IsPacked && other.IsPacked)
        {
            return base.Equals(other);
        }
        if (_value != other._value) return false;
        return true;
    }
    public override bool Equals(object? obj) => obj is PackableOctets other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackableOctets));
        hasher.Add(_value);
        return hasher.ToHashCode();
    }
    public static bool operator ==(PackableOctets? left, PackableOctets? right) => left is not null ? left.Equals(right) : right is null;
    public static bool operator !=(PackableOctets? left, PackableOctets? right) => left is not null ? !left.Equals(right) : right is not null;
}
