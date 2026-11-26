using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;
using System.Buffers;
using System.Data;
using System.IO;
using System.Numerics;

namespace Testing.ModelsGeneric.NetStrux;

public abstract partial class Couple<T1, T2> : EntityBase, ICouple<T1, T2>, IEquatable<Couple<T1, T2>>, IPackable<Couple<T1, T2>>
{
    public const int EntityId = 2;
    private BlockB064 _block = default;
    private static readonly int DeclaredBlockSize = 64; // todo generated
    public new static readonly int BlockOffset = DTOMaker.Runtime.NetStrux.EntityBase.TotalLength;
    public new static readonly int BlockLength = DeclaredBlockSize;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly BlockMap Field001_Map = Field000_Map.AddField<T1>(Field001_Size);
    private static readonly FieldDefn<T1> Field001_Def = (FieldDefn<T1>)Field001_Map.LastAdded;

    public T1 Item1
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = 32; // todo generated
    private static readonly BlockMap Field002_Map = Field001_Map.AddField<T2>(Field002_Size);
    private static readonly FieldDefn<T2> Field002_Def = (FieldDefn<T2>)Field002_Map.LastAdded;

    public T2 Item2
    {
        get => Field002_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field002_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field002_Map;
    private static readonly BlockMap Checked_Map = Field999_Map
        .CheckDeclaredBlockSize(DeclaredBlockSize)
        .AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();

    // ==================== fields end ========================================

    protected Couple(int entityId) : base(entityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Couple<T1, T2>), FirstMapError);
    }
    protected Couple(int entityId, ReadOnlySpan<byte> buffer) : base(entityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Couple<T1, T2>), FirstMapError);
        _block.TryRead(buffer.Slice(BlockOffset, BlockLength));
    }

    protected Couple(Couple<T1, T2> source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Couple<T1, T2>), FirstMapError);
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

    public static Couple<T1, T2> DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        throw new InvalidOperationException($"Cannot deserialize abstract open generic type");
    }

    public bool Equals(Couple<T1, T2>? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (other._block != this._block) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Couple<T1, T2> other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Couple<T1, T2>));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class MyCoupleA : Couple<int, string>, IMyCoupleA, IEquatable<MyCoupleA>, IPackable<MyCoupleA>
{
    public new const int EntityId = 11;
    private BlockB008 _block = default;
    private static readonly int DeclaredBlockSize = 8;
    public new static readonly int BlockOffset = Couple<int, string>.TotalLength;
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

    protected override IEntityBase OnShallowCopy() => new MyCoupleA(this);

    public MyCoupleA() : base(MyCoupleA.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleA), FirstMapError);
    }
    public MyCoupleA(ReadOnlySpan<byte> buffer) : base(MyCoupleA.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleA), FirstMapError);
        _block.TryRead(buffer.Slice(BlockOffset, BlockLength));
    }

    public MyCoupleA(MyCoupleA source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleA), FirstMapError);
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

    public static MyCoupleA DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        // todo check entityid
        return new MyCoupleA(buffer);
    }

    public bool Equals(MyCoupleA? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (other._block != this._block) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is MyCoupleA other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(MyCoupleA));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}
