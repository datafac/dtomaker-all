using System;

namespace DTOMaker.Runtime;

public sealed class PackableStringOld : PackableBase<string>, IEquatable<PackableStringOld>
{
    private readonly string? _value;
    protected override string? OnGetValue() => _value;

    public PackableStringOld(ReadOnlySpan<byte> span) : base(false, true, span) => _value = null;
    public PackableStringOld(string? value) : base(true, false, ReadOnlyMemory<byte>.Empty) => _value = value;
    private PackableStringOld(bool hasValue, bool isPacked, string? value, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _value = value;
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_value is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressText(_value, target);
        return (false, embedded, compressed);
    }

    protected override IPackable<string> OnNewPacked(ReadOnlyMemory<byte> memory) => new PackableStringOld(true, true, _value, memory);
    protected override IPackable<string> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        if (valueIsNull) return new PackableStringOld(true, true, null, _memory);
#if NET5_0_OR_GREATER
        string value = System.Text.Encoding.UTF8.GetString(data.Span);
#else
        string value = System.Text.Encoding.UTF8.GetString(data.ToArray()); // required alloc
#endif
        return new PackableStringOld(true, true, value, _memory);
    }

    public bool Equals(PackableStringOld? other)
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
    public override bool Equals(object? obj) => obj is PackableStringOld other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackableStringOld));
        hasher.Add(_value);
        return hasher.ToHashCode();
    }
    public static bool operator ==(PackableStringOld? left, PackableStringOld? right) => left is not null ? left.Equals(right) : right is null;
    public static bool operator !=(PackableStringOld? left, PackableStringOld? right) => left is not null ? !left.Equals(right) : right is not null;
}
