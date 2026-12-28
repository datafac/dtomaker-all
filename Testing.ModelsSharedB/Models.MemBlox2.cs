using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.MemBlox2.Runtime;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.Collections.Generic;
using System.Text;
using Testing.ModelsSharedA;

namespace Testing.ModelsSharedB.MemBlox2;

public sealed partial class NamedValue : EntityBase, INamedValue, IEquatable<NamedValue>, IBinarySerializable<NamedValue>
{
    //public const string ExtEntIdConst = "c8248c11-4dbc-4e92-910e-6bf97fb75bb7"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterEntity<INamedValue, NamedValue>();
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

