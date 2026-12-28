using DTOMaker.Models;
using System;

namespace DTOMaker.Runtime;

public sealed class PackableEntity<TIntf, TImpl> : PackableBase<TIntf>, IEquatable<PackableEntity<TIntf, TImpl>>
    where TIntf : class, IEntityBase
    where TImpl : TIntf, IBinarySerializable<TImpl>, IEquatable<TImpl>
{
    private readonly TImpl? _concrete;
    protected override TIntf? OnGetValue() => _concrete;

    public PackableEntity(ReadOnlySpan<byte> memory) : base(false, true, memory) => _concrete = default;
    public PackableEntity(TImpl? concrete) : base(true, false, ReadOnlyMemory<byte>.Empty) => _concrete = concrete;
    private PackableEntity(bool hasValue, bool isPacked, TImpl? concrete, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _concrete = concrete;
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_concrete is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_concrete.Serialize(), target);
        return (false, embedded, compressed);
    }

    protected override IPackable<TIntf> OnNewPacked(ReadOnlyMemory<byte> memory) => new PackableEntity<TIntf, TImpl>(true, true, _concrete, memory);

    protected override IPackable<TIntf> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        TImpl? concrete = default;
        if (!valueIsNull)
        {
#if NET5_0_OR_GREATER
            concrete = TImpl.DeserializeFrom(data.Span);
#else
            // todo provide a factory method for this
            throw new NotImplementedException($"Type '{typeof(TImpl).FullName}' does not implement static abstract method: DeserializeFrom");
#endif
        }
        return new PackableEntity<TIntf, TImpl>(true, true, concrete, _memory);
    }

    public bool Equals(PackableEntity<TIntf, TImpl>? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (this.IsPacked && other.IsPacked)
        {
            return base.Equals(other);
        }
        if (_concrete is null)
        {
            return other._concrete is null;
        }
        else
        {
            return other._concrete is null
                ? false
                : _concrete.Equals(other._concrete);
        }
    }
    public override bool Equals(object? obj) => obj is PackableEntity<TIntf, TImpl> other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackableEntity<TIntf, TImpl>));
        hasher.Add(_concrete);
        return hasher.ToHashCode();
    }
    public static bool operator ==(PackableEntity<TIntf, TImpl>? left, PackableEntity<TIntf, TImpl>? right) => left is not null ? left.Equals(right) : right is null;
    public static bool operator !=(PackableEntity<TIntf, TImpl>? left, PackableEntity<TIntf, TImpl>? right) => left is not null ? !left.Equals(right) : right is not null;
}
