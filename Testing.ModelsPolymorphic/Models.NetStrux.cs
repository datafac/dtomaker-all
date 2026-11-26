using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;
using System.Buffers;
using System.IO;

namespace Testing.ModelsPolymorphic.NetStrux;

public abstract partial class NumberBase : DTOMaker.Runtime.NetStrux.EntityBase, INumberBase, IEquatable<NumberBase>, IPackable<NumberBase>
{
    private BlockB008 _block = default; // todo placeholder
    private static readonly int DeclaredBlockSize = 8; // todo generated
    public new static readonly int BlockOffset = DTOMaker.Runtime.NetStrux.EntityBase.TotalLength;
    public new static readonly int BlockLength = DeclaredBlockSize;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field000_Map;
    private static readonly BlockMap Checked_Map = Field999_Map
        .CheckDeclaredBlockSize(DeclaredBlockSize)
        .AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();

    // ==================== fields end ========================================

    protected NumberBase(int entityId) : base(entityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
    }
    protected NumberBase(int entityId, ReadOnlySpan<byte> buffer) : base(entityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
        _block.TryRead(buffer.Slice(BlockOffset, BlockLength));
    }
    protected NumberBase(NumberBase source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
        _block = source._block;
    }

    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _block.WriteTo(target.Slice(BlockOffset, BlockLength));
    }

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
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
    public const int EntityId = 3;
    private BlockB008 _block = default;
    private static readonly int DeclaredBlockSize = 8; // todo generated
    public new static readonly int BlockOffset = NumberBase.TotalLength;
    public new static readonly int BlockLength = DeclaredBlockSize;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly BlockMap Field001_Map = Field000_Map.AddField<Double>(Field001_Size);
    private static readonly FieldDefn<Double> Field001_Def = (FieldDefn<Double>)Field001_Map.LastAdded;

    public Double Value
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field001_Map;
    private static readonly BlockMap Checked_Map = Field999_Map
        .CheckDeclaredBlockSize(DeclaredBlockSize)
        .AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new FloatNumber(this);

    public FloatNumber() : base(FloatNumber.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
    }
    public FloatNumber(ReadOnlySpan<byte> buffer) : base(FloatNumber.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
        _block.TryRead(buffer.Slice(BlockOffset, BlockLength));
    }
    public FloatNumber(FloatNumber source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
        _block = source._block;
    }

    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _block.WriteTo(target.Slice(BlockOffset, BlockLength));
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
        if (other._block != this._block) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is FloatNumber other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(FloatNumber));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class WholeNumber : NumberBase, IWholeNumber, IEquatable<WholeNumber>, IPackable<WholeNumber>
{
    public const int EntityId = 4;
    private BlockB008 _block = default;
    private static readonly int DeclaredBlockSize = 8; // todo generated
    public new static readonly int BlockOffset = NumberBase.TotalLength;
    public new static readonly int BlockLength = DeclaredBlockSize;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly BlockMap Field001_Map = Field000_Map.AddField<Int64>(Field001_Size);
    private static readonly FieldDefn<Int64> Field001_Def = (FieldDefn<Int64>)Field001_Map.LastAdded;

    public Int64 Value
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field001_Map;
    private static readonly BlockMap Checked_Map = Field999_Map
        .CheckDeclaredBlockSize(DeclaredBlockSize)
        .AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new WholeNumber(this);

    public WholeNumber() : base(WholeNumber.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
    }
    public WholeNumber(ReadOnlySpan<byte> buffer) : base(WholeNumber.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
        _block.TryRead(buffer.Slice(BlockOffset, BlockLength));
    }
    public WholeNumber(WholeNumber source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
        _block = source._block;
    }

    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _block.WriteTo(target.Slice(BlockOffset, BlockLength));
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
        if (other._block != this._block) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is WholeNumber other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(WholeNumber));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}
