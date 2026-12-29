using DataFac.Memory;
using System;

namespace DTOMaker.Runtime;

public sealed class PackableOctetsOld : PackableBase<Octets>, IEquatable<PackableOctetsOld>
{
    private readonly Octets? _value;
    protected override Octets? OnGetValue() => _value;

    public PackableOctetsOld(ReadOnlySpan<byte> memory) : base(false, true, memory) => _value = null;
    public PackableOctetsOld(Octets? value) : base(true, false, ReadOnlyMemory<byte>.Empty) => _value = value;
    private PackableOctetsOld(bool hasValue, bool isPacked, Octets? value, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _value = value;
    protected override IPackable<Octets> OnNewPacked(ReadOnlyMemory<byte> memory) => new PackableOctetsOld(true, true, _value, memory);
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_value is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_value.AsMemory(), target);
        return (false, embedded, compressed);
    }
    protected override IPackable<Octets> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        return valueIsNull
            ? new PackableOctetsOld(true, true, null, _memory)
            : new PackableOctetsOld(true, true, Octets.Wrap(data), _memory);
    }

    public bool Equals(PackableOctetsOld? other)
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
    public override bool Equals(object? obj) => obj is PackableOctetsOld other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackableOctetsOld));
        hasher.Add(_value);
        return hasher.ToHashCode();
    }
    public static bool operator ==(PackableOctetsOld? left, PackableOctetsOld? right) => left is not null ? left.Equals(right) : right is null;
    public static bool operator !=(PackableOctetsOld? left, PackableOctetsOld? right) => left is not null ? !left.Equals(right) : right is not null;
}
