using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;
using System.Text;

namespace Testing.ModelsBasic.NetStrux;

public sealed partial class Nothing : EntityBase, INothing, IEquatable<Nothing>, IBinarySerializable<Nothing>
{
    public const int EntityId = 1;
    private static readonly string? RegistrationError = RegisterEntity<INothing, Nothing>(EntityId);

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new Nothing(this);

    public Nothing() : base(Nothing.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Nothing), FirstMapError);
    }
    public Nothing(ReadOnlySpan<byte> buffer) : base(Nothing.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Nothing), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public Nothing(Nothing source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Nothing), FirstMapError);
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

    public static Nothing DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new Nothing(buffer);
    }

    public bool Equals(Nothing? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Nothing other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Nothing));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

public sealed partial class Simple : EntityBase, ISimple, IEquatable<Simple>, IBinarySerializable<Simple>
{
    public const int EntityId = 2;
    private static readonly string? RegistrationError = RegisterEntity<ISimple, Simple>(EntityId);

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<Int64>("Field1", Field001_Size);
    private static readonly FieldDefn<Int64> Field001_Def = (FieldDefn<Int64>)Field001_Map.GetLastField();

    public Int64 Field1
    {
        get => Field001_Def.ReadFrom(_memory);
        set => Field001_Def.WriteTo(_memory, IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = null; // todo generated
    private static readonly FieldMap Field002_Map = Field001_Map.AddField<Int64?>("Field2", Field002_Size);
    private static readonly FieldDefn<Int64?> Field002_Def = (FieldDefn<Int64?>)Field002_Map.GetLastField();

    public Int64? Field2
    {
        get => Field002_Def.ReadFrom(_memory);
        set => Field002_Def.WriteTo(_memory, IfNotFrozen(value));
    }

    // -------------------- Field003 ----------------------------------------
    private static readonly int? Field003_Size = 32; // todo generated
    private static readonly FieldMap Field003_Map = Field002_Map.AddField<String?>("Field3", Field003_Size);
    private static readonly FieldDefn<String?> Field003_Def = (FieldDefn<String?>)Field003_Map.GetLastField();

    public String? Field3
    {
        get
        {
            ReadOnlySpan<byte> fieldSpan = _memory.Slice(Field003_Def.ValueOffset, Field003_Def.ValueLength).Span;
            return Codec_String_NE.ReadFromSpan(fieldSpan);
        }
        set
        {
            ThrowIfFrozen();
            Span<byte> fieldSpan = _memory.Slice(Field003_Def.ValueOffset, Field003_Def.ValueLength).Span;
            Codec_String_NE.WriteToSpan(fieldSpan, value);
        }
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field003_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new Simple(this);

    public Simple() : base(Simple.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
    }
    public Simple(ReadOnlySpan<byte> buffer) : base(Simple.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public Simple(Simple source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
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

    public static Simple DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new Simple(buffer);
    }

    public bool Equals(Simple? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Simple other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Simple));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

public sealed partial class Large : EntityBase, ILarge, IEquatable<Large>, IBinarySerializable<Large>
{
    public const int EntityId = 3;
    private static readonly string? RegistrationError = RegisterEntity<ILarge, Large>(EntityId);

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 256; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<String>("Field1", Field001_Size);
    private static readonly FieldDefn<String> Field001_Def = (FieldDefn<String>)Field001_Map.GetLastField();

    public String Field1
    {
        get
        {
            ReadOnlySpan<byte> fieldSpan = _memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength).Span;
            return Codec_String_NE.ReadFromSpan(fieldSpan) ?? string.Empty;
        }
        set
        {
            ThrowIfFrozen();
            Span<byte> fieldSpan = _memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength).Span;
            Codec_String_NE.WriteToSpan(fieldSpan, value);
        }
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = 256; // todo generated
    private static readonly FieldMap Field002_Map = Field001_Map.AddField<String>("Field2", Field002_Size);
    private static readonly FieldDefn<String> Field002_Def = (FieldDefn<String>)Field002_Map.GetLastField();

    public String Field2
    {
        get
        {
            ReadOnlySpan<byte> fieldSpan = _memory.Slice(Field002_Def.ValueOffset, Field002_Def.ValueLength).Span;
            return Codec_String_NE.ReadFromSpan(fieldSpan) ?? string.Empty;
        }
        set
        {
            ThrowIfFrozen();
            Span<byte> fieldSpan = _memory.Slice(Field002_Def.ValueOffset, Field002_Def.ValueLength).Span;
            Codec_String_NE.WriteToSpan(fieldSpan, value);
        }
    }

    // -------------------- Field003 ----------------------------------------
    private static readonly int? Field003_Size = 256; // todo generated
    private static readonly FieldMap Field003_Map = Field002_Map.AddField<String>("Field3", Field003_Size);
    private static readonly FieldDefn<String> Field003_Def = (FieldDefn<String>)Field003_Map.GetLastField();

    public String Field3
    {
        get
        {
            ReadOnlySpan<byte> fieldSpan = _memory.Slice(Field003_Def.ValueOffset, Field003_Def.ValueLength).Span;
            return Codec_String_NE.ReadFromSpan(fieldSpan) ?? string.Empty;
        }
        set
        {
            ThrowIfFrozen();
            Span<byte> fieldSpan = _memory.Slice(Field003_Def.ValueOffset, Field003_Def.ValueLength).Span;
            Codec_String_NE.WriteToSpan(fieldSpan, value);
        }
    }

    // -------------------- Field004 ----------------------------------------
    private static readonly int? Field004_Size = 256; // todo generated
    private static readonly FieldMap Field004_Map = Field003_Map.AddField<String>("Field4", Field004_Size);
    private static readonly FieldDefn<String> Field004_Def = (FieldDefn<String>)Field004_Map.GetLastField();

    public String Field4
    {
        get
        {
            ReadOnlySpan<byte> fieldSpan = _memory.Slice(Field004_Def.ValueOffset, Field004_Def.ValueLength).Span;
            return Codec_String_NE.ReadFromSpan(fieldSpan) ?? string.Empty;
        }
        set
        {
            ThrowIfFrozen();
            Span<byte> fieldSpan = _memory.Slice(Field004_Def.ValueOffset, Field004_Def.ValueLength).Span;
            Codec_String_NE.WriteToSpan(fieldSpan, value);
        }
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field004_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new Large(this);

    public Large() : base(Large.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Large), FirstMapError);
    }
    public Large(ReadOnlySpan<byte> buffer) : base(Large.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Large), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public Large(Large source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Large), FirstMapError);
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

    public static Large DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new Large(buffer);
    }

    public bool Equals(Large? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Large other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Large));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

