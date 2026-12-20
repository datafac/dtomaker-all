using DTOMaker.Models;
using System;

namespace DTOMaker.Runtime;

public sealed class PackableEntity<TPublic, TConcrete> : PackableBase<TPublic>
    where TPublic : class, IEntityBase
    where TConcrete : TPublic, IBinarySerializable<TConcrete>
{
    private readonly TConcrete? _concrete;
    protected override TPublic? OnGetValue() => _concrete;

    public PackableEntity(ReadOnlyMemory<byte> memory) : base(false, true, memory) => _concrete = default;
    public PackableEntity(ReadOnlySpan<byte> memory) : base(false, true, memory) => _concrete = default;
    public PackableEntity(TConcrete? concrete) : base(true, false, ReadOnlyMemory<byte>.Empty) => _concrete = concrete;
    private PackableEntity(bool hasValue, bool isPacked, TConcrete? concrete, ReadOnlyMemory<byte> memory) : base(hasValue, isPacked, memory) => _concrete = concrete;
    protected override (bool isNull, bool embedded, ReadOnlyMemory<byte> compressed) OnCompressValue(Span<byte> target)
    {
        if (_concrete is null) return (true, false, ReadOnlyMemory<byte>.Empty);
        (bool embedded, ReadOnlyMemory<byte> compressed) = BlobHelpers.CompressData(_concrete.Serialize(), target);
        return (false, embedded, compressed);
    }

    protected override IPackable<TPublic> OnNewPacked(ReadOnlyMemory<byte> memory) => new PackableEntity<TPublic, TConcrete>(true, true, _concrete, memory);

    protected override IPackable<TPublic> OnNewUnpacked(bool valueIsNull, ReadOnlyMemory<byte> data)
    {
        TConcrete? concrete = default;
        if (!valueIsNull)
        {
#if NET5_0_OR_GREATER
            concrete = TConcrete.DeserializeFrom(data.Span);
#else
            // todo provide a factory method for this
            throw new NotImplementedException($"Type '{typeof(TConcrete).FullName}' does not implement static abstract method: DeserializeFrom");
#endif
        }
        return new PackableEntity<TPublic, TConcrete>(true, true, concrete, _memory);
    }
}
