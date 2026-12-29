using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.MemBlox2.Runtime;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Testing.ModelsSharedA;
using Testing.ModelsSharedA.MemBlox2;

namespace Testing.ModelsSharedB.MemBlox2;

public abstract partial class VarNumber : Variant, IVarNumber, IEquatable<VarNumber>, IBinarySerializable<VarNumber>
{
    //public const string ExtEntIdConst = "a6c51bfa-8b51-491a-9b8a-a11e092e3431"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterAbstractEntity<IVarNumber, VarNumber>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IVarNumber>();

    // ==================== fields begin ========================================
    private BlockB000 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(GetRegisteredBlockSize<IVarNumber>());

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = Variant.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected VarNumber(Guid extEntId) : base(extEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarNumber), FirstMapError);
    }
    protected VarNumber(Guid extEntId, ReadOnlySpan<byte> source) : base(extEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarNumber), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    protected VarNumber(VarNumber source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarNumber), FirstMapError);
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

    public static VarNumber DeserializeFrom(ReadOnlySpan<byte> source)
    {
        throw new NotImplementedException();
    }

    public bool Equals(VarNumber? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is VarNumber other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(VarNumber));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class VarSInt64 : VarNumber, IVarSInt64, IEquatable<VarSInt64>, IBinarySerializable<VarSInt64>
{
    public const string ExtEntIdConst = "9b7cfc0b-a7ad-4179-8d43-d321885ff84a"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IVarSInt64, VarSInt64>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IVarSInt64>();

    // ==================== fields begin ========================================
    private BlockB008 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB008>(GetRegisteredBlockSize<IVarSInt64>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<Int64>("Value", Field001_Size);
    private static readonly FieldDefn<Int64> Field001_Def = (FieldDefn<Int64>)Field001_Map.GetLastField();

    public Int64 Value
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = VarNumber.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new VarSInt64(this);

    public VarSInt64() : base(VarSInt64.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarSInt64), FirstMapError);
    }
    public VarSInt64(ReadOnlySpan<byte> source) : base(VarSInt64.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarSInt64), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    public VarSInt64(VarSInt64 source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarSInt64), FirstMapError);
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

    public static VarSInt64 DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new VarSInt64(source);
    }

    public bool Equals(VarSInt64? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is VarSInt64 other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(VarSInt64));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class VarReal64 : VarNumber, IVarReal64, IEquatable<VarReal64>, IBinarySerializable<VarReal64>
{
    public const string ExtEntIdConst = "ae36fa62-5a62-4ed5-8a8b-b26a4601fdb5"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IVarReal64, VarReal64>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IVarReal64>();

    // ==================== fields begin ========================================
    private BlockB008 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB008>(GetRegisteredBlockSize<IVarReal64>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<Double>("Value", Field001_Size);
    private static readonly FieldDefn<Double> Field001_Def = (FieldDefn<Double>)Field001_Map.GetLastField();

    public Double Value
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = VarNumber.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new VarReal64(this);

    public VarReal64() : base(VarReal64.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarReal64), FirstMapError);
    }
    public VarReal64(ReadOnlySpan<byte> source) : base(VarReal64.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarReal64), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    public VarReal64(VarReal64 source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(VarReal64), FirstMapError);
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

    public static VarReal64 DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new VarReal64(source);
    }

    public bool Equals(VarReal64? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is VarReal64 other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(VarReal64));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}
public sealed partial class NamedValue : EntityBase, INamedValue, IEquatable<NamedValue>, IBinarySerializable<NamedValue>
{
    //public const string ExtEntIdConst = "c8248c11-4dbc-4e92-910e-6bf97fb75bb7"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<INamedValue, NamedValue>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<INamedValue>();

    // ==================== fields begin ========================================
    private BlockB128 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB128>(GetRegisteredBlockSize<INamedValue>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<String>("Entity", Field001_Size);
    private static readonly FieldDefn<String> Field001_Def = (FieldDefn<String>)Field001_Map.GetLastField();

    public String Name
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = 64; // todo generated
    private static readonly FieldMap Field002_Map = Field001_Map.AddField<IPackable<IVariant>>("Entity", Field002_Size);
    private static readonly FieldDefn<IPackable<IVariant>> Field002_Def = (FieldDefn<IPackable<IVariant>>)Field002_Map.GetLastField();

    public IPackable<IVariant> Value
    {
        get => Field002_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field002_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field002_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new NamedValue(this);

    public NamedValue() : base(NamedValue.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NamedValue), FirstMapError);
    }
    public NamedValue(ReadOnlySpan<byte> source) : base(NamedValue.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NamedValue), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public NamedValue(NamedValue source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NamedValue), FirstMapError);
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

    public static NamedValue DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new NamedValue(source);
    }

    public bool Equals(NamedValue? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is NamedValue other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(NamedValue));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

