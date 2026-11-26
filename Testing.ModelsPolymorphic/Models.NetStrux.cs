using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;
using System.Buffers;
using System.IO;

namespace Testing.ModelsPolymorphic.NetStrux;

public abstract partial class NumberBase : EntityBase, INumberBase, IEquatable<NumberBase>, IPackable<NumberBase>
{

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field000_Map;
    private static readonly BlockMap Checked_Map = Field999_Map.AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();
    public new static readonly int BlockLength = Checked_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected NumberBase(int entityId) : base(entityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
    }
    protected NumberBase(int entityId, ReadOnlySpan<byte> buffer) : base(entityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }
    protected NumberBase(NumberBase source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
        source._memory.CopyTo(_memory);
    }

    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _memory.Span.CopyTo(target.Slice(BlockOffset, BlockLength));
    }

    public static NumberBase DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        var entityId = GetHeader(buffer).EntityId;
        return entityId switch
        {
            FloatNumber.EntityId => new FloatNumber(buffer),
            WholeNumber.EntityId => new WholeNumber(buffer),
            _ => throw new InvalidDataException($"Unexpected entity id: {entityId}")
        };
    }

    public bool Equals(NumberBase? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is NumberBase other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(NumberBase));
        return hasher.ToHashCode();
    }
}

public sealed partial class FloatNumber : NumberBase, IFloatNumber, IEquatable<FloatNumber>, IPackable<FloatNumber>
{
    public const int EntityId = 4;

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly BlockMap Field001_Map = Field000_Map.AddField<Double>(Field001_Size);
    private static readonly FieldDefn<Double> Field001_Def = (FieldDefn<Double>)Field001_Map.LastAdded;

    public Double Value
    {
        get => Field001_Def.ReadFromSpan(_memory.Span);
        set => Field001_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field001_Map;
    private static readonly BlockMap Checked_Map = Field999_Map.AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();
    public new static readonly int BlockLength = Checked_Map.BlockSize;
    public new static readonly int BlockOffset = NumberBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new FloatNumber(this);

    public FloatNumber() : base(FloatNumber.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
    }
    public FloatNumber(ReadOnlySpan<byte> buffer) : base(FloatNumber.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }
    public FloatNumber(FloatNumber source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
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

    public static FloatNumber DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new FloatNumber(buffer);
    }

    public bool Equals(FloatNumber? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is FloatNumber other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(FloatNumber));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

public sealed partial class WholeNumber : NumberBase, IWholeNumber, IEquatable<WholeNumber>, IPackable<WholeNumber>
{
    public const int EntityId = 5;

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly BlockMap Field001_Map = Field000_Map.AddField<Int64>(Field001_Size);
    private static readonly FieldDefn<Int64> Field001_Def = (FieldDefn<Int64>)Field001_Map.LastAdded;

    public Int64 Value
    {
        get => Field001_Def.ReadFromSpan(_memory.Span);
        set => Field001_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field001_Map;
    private static readonly BlockMap Checked_Map = Field999_Map.AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();
    public new static readonly int BlockLength = Checked_Map.BlockSize;
    public new static readonly int BlockOffset = NumberBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new WholeNumber(this);

    public WholeNumber() : base(WholeNumber.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
    }
    public WholeNumber(ReadOnlySpan<byte> buffer) : base(WholeNumber.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }
    public WholeNumber(WholeNumber source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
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

    public static WholeNumber DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new WholeNumber(buffer);
    }

    public bool Equals(WholeNumber? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is WholeNumber other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(WholeNumber));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}
