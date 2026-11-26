using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;
using System.Buffers;
using System.Text;

namespace Testing.ModelsBasic.NetStrux;

public sealed partial class NothingV2 : EntityBase, INothingV2, IEquatable<NothingV2>, IPackable<NothingV2>
{
    public const int EntityId = 1;
    private Memory<byte> _memory = Memory<byte>.Empty;
    private static readonly int DeclaredBlockSize = 0; // todo generated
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

    protected override IEntityBase OnShallowCopy() => new NothingV2(this);

    public NothingV2() : base(NothingV2.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NothingV2), FirstMapError);
    }
    public NothingV2(ReadOnlySpan<byte> buffer) : base(NothingV2.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NothingV2), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public NothingV2(NothingV2 source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NothingV2), FirstMapError);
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

    public static NothingV2 DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new NothingV2(buffer);
    }

    public bool Equals(NothingV2? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is NothingV2 other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(NothingV2));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

public sealed partial class SimpleV2 : DTOMaker.Runtime.NetStrux.EntityBase, ISimpleV2, IEquatable<SimpleV2>, IPackable<SimpleV2>
{
    public const int EntityId = 2;
    private Memory<byte> _memory = new byte[64];
    private static readonly int DeclaredBlockSize = 64; // todo generated
    public new static readonly int BlockOffset = DTOMaker.Runtime.NetStrux.EntityBase.TotalLength;
    public new static readonly int BlockLength = DeclaredBlockSize;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields begin ========================================
    private static readonly BlockMap Field000_Map = BlockMap.Empty;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly BlockMap Field001_Map = Field000_Map.AddField<Int64>(Field001_Size);
    private static readonly FieldDefn<Int64> Field001_Def = (FieldDefn<Int64>)Field001_Map.LastAdded;

    public Int64 Field1
    {
        get => Field001_Def.ReadFromSpan(_memory.Span);
        set => Field001_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = null; // todo generated
    private static readonly BlockMap Field002_Map = Field001_Map.AddField<Int64?>(Field002_Size);
    private static readonly FieldDefn<Int64?> Field002_Def = (FieldDefn<Int64?>)Field002_Map.LastAdded;

    public Int64? Field2
    {
        get => Field002_Def.ReadFromSpan(_memory.Span);
        set => Field002_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- Field003 ----------------------------------------
    private static readonly int? Field003_Size = 32; // todo generated
    private static readonly BlockMap Field003_Map = Field002_Map.AddField<String?>(Field003_Size);
    private static readonly FieldDefn<String?> Field003_Def = (FieldDefn<String?>)Field003_Map.LastAdded;

    public String? Field3
    {
        get => Field003_Def.ReadFromSpan(_memory.Span);
        set => Field003_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly BlockMap Field999_Map = Field003_Map;
    private static readonly BlockMap Checked_Map = Field999_Map
        .CheckDeclaredBlockSize(DeclaredBlockSize)
        .AddValidationErrors();
    private static readonly string? FirstMapError = Checked_Map.GetFirstError();

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new SimpleV2(this);

    public SimpleV2() : base(SimpleV2.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(SimpleV2), FirstMapError);
    }
    public SimpleV2(ReadOnlySpan<byte> buffer) : base(SimpleV2.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(SimpleV2), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public SimpleV2(SimpleV2 source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(SimpleV2), FirstMapError);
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

    public static SimpleV2 DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new SimpleV2(buffer);
    }

    public bool Equals(SimpleV2? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is SimpleV2 other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(SimpleV2));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

