using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;


namespace Testing.ModelsPackable.NetStrux;

public sealed partial class PackedString : EntityBase, IPackedString, IEquatable<PackedString>, IBinarySerializable<PackedString>
{
    public const int EntityId = 1;

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<PackableString>("StringContent", Field001_Size);
    private static readonly FieldDefn<PackableString> Field001_Def = (FieldDefn<PackableString>)Field001_Map.GetLastField();

    public PackableString StringContent

    {
        get => Field001_Def.ReadFrom(_memory);
        set => Field001_Def.WriteTo(_memory, IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError();
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new PackedString(this);

    public PackedString() : base(PackedString.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedString), FirstMapError);
    }
    public PackedString(ReadOnlySpan<byte> buffer) : base(PackedString.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedString), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public PackedString(PackedString source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedString), FirstMapError);
        source._memory.CopyTo(_memory);
    }

    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _memory.Span.CopyTo(target.Slice(BlockOffset, BlockLength));
    }

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
    }

    public static PackedString DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new PackedString(buffer);
    }

    public bool Equals(PackedString? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedString other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackedString));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

public sealed partial class PackedOctets : EntityBase, IPackedOctets, IEquatable<PackedOctets>, IBinarySerializable<PackedOctets>
{
    public const int EntityId = 2;

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<PackableOctets>("BinaryContent", Field001_Size);
    private static readonly FieldDefn<PackableOctets> Field001_Def = (FieldDefn<PackableOctets>)Field001_Map.GetLastField();

    public PackableOctets BinaryContent

    {
        get => Field001_Def.ReadFrom(_memory);
        set => Field001_Def.WriteTo(_memory, IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError();
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new PackedOctets(this);

    public PackedOctets() : base(PackedOctets.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedOctets), FirstMapError);
    }
    public PackedOctets(ReadOnlySpan<byte> buffer) : base(PackedOctets.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedOctets), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public PackedOctets(PackedOctets source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedOctets), FirstMapError);
        source._memory.CopyTo(_memory);
    }

    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _memory.Span.CopyTo(target.Slice(BlockOffset, BlockLength));
    }

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
    }

    public static PackedOctets DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new PackedOctets(buffer);
    }

    public bool Equals(PackedOctets? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedOctets other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackedOctets));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

