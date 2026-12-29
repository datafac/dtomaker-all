using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.MemBlox2.Runtime;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.IO;

namespace Testing.ModelsSharedA.MemBlox2;

public abstract partial class Variant : EntityBase, IVariant, IEquatable<Variant>, IBinarySerializable<Variant>
{
    //public const string ExtEntIdConst = "3b7d9a75-b187-4bd1-8895-d83d684a0783"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterAbstractEntity<IVariant, Variant>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IVariant>();

    // ==================== fields begin ========================================
    private BlockB000 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(GetRegisteredBlockSize<IVariant>());

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected Variant(Guid extEntId) : base(extEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Variant), FirstMapError);
    }
    protected Variant(Guid extEntId, ReadOnlySpan<byte> source) : base(extEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Variant), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    protected Variant(Variant source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Variant), FirstMapError);
        _block = source._block;
    }

    protected override void OnDeserialize(ReadOnlySpan<byte> source)
    {
        base.OnDeserialize(source);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _block.WriteTo(0, BlockLength, target.Slice(BlockOffset, BlockLength));
    }

    // todo make this static global
    private static EntityBase CreateNewFromSpan(ReadOnlySpan<byte> source)
    {
        throw new NotImplementedException();
    }

    public static Variant DeserializeFrom(ReadOnlySpan<byte> source)
    {
        var entityId = GetHeader(source).ExtEntId;
        var registration = GetRegisteredEntity(entityId);
        if(!registration.HasValue) throw new InvalidDataException($"No entity type regsietered for id: {entityId:D}");
        EntityBase? untyped = registration.CreateNew() ?? throw new InvalidDataException($"Create failed for entity id: {entityId:D}");
        untyped.Deserialize(source);
        var entity = untyped as Variant ?? throw new InvalidDataException($"Entity of type '{untyped.GetType().FullName}' cannot be cast to '{typeof(Variant).FullName}'");
        return entity;

        //old
        //return entityId.ToString("D") switch
        //{
        //    VarNull.ExtEntIdConst => new VarNull(source),
        //    VarBool.ExtEntIdConst => new VarBool(source),
        //    _ => UnhandledEntityId(entityId)
        //};
    }

    public bool Equals(Variant? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Variant other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Variant));
        return hasher.ToHashCode();
    }
}

public sealed partial class VarNull : Variant, IVarNull, IEquatable<VarNull>, IBinarySerializable<VarNull>
{
    public const string ExtEntIdConst = "a6c51bfa-8b51-491a-9b8a-a11e092e3431"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IVarNull, VarNull>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IVarNull>();

    // ==================== fields begin ========================================
    private BlockB000 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(GetRegisteredBlockSize<IVarNull>());

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = Variant.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new VarNull(this);

    public VarNull() : base(VarNull.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarNull), FirstMapError);
    }
    public VarNull(ReadOnlySpan<byte> source) : base(VarNull.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarNull), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    public VarNull(VarNull source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarNull), FirstMapError);
        _block = source._block;
    }

    protected override void OnDeserialize(ReadOnlySpan<byte> source)
    {
        base.OnDeserialize(source);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _block.WriteTo(0, BlockLength, target.Slice(BlockOffset, BlockLength));
    }

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
    }

    public static VarNull DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new VarNull(source);
    }

    public bool Equals(VarNull? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is VarNull other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(VarNull));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class VarBool : Variant, IVarBool, IEquatable<VarBool>, IBinarySerializable<VarBool>
{
    public const string ExtEntIdConst = "bffde9ff-41f2-4813-a5b1-849d918e9631"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IVarBool, VarBool>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IVarBool>();

    // ==================== fields begin ========================================
    private BlockB001 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB001>(GetRegisteredBlockSize<IVarBool>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<Boolean>("Value", Field001_Size);
    private static readonly FieldDefn<Boolean> Field001_Def = (FieldDefn<Boolean>)Field001_Map.GetLastField();

    public Boolean Value
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = Variant.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new VarBool(this);

    public VarBool() : base(VarBool.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarBool), FirstMapError);
    }
    public VarBool(ReadOnlySpan<byte> source) : base(VarBool.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarBool), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    public VarBool(VarBool source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarBool), FirstMapError);
        _block = source._block;
    }

    protected override void OnDeserialize(ReadOnlySpan<byte> source)
    {
        base.OnDeserialize(source);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _block.WriteTo(0, BlockLength, target.Slice(BlockOffset, BlockLength));
    }

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
    }

    public static VarBool DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new VarBool(source);
    }

    public bool Equals(VarBool? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is VarBool other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(VarBool));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}
