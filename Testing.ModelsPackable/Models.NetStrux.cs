using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;
using static System.Net.Mime.MediaTypeNames;


namespace Testing.ModelsPackable.NetStrux;

public sealed partial class PackedString : EntityBase, IPackedString, IEquatable<PackedString>, IBinarySerializable<PackedString>
{
    public const int EntityId = 11;
    private static readonly string? RegistrationError = RegisterEntity<IPackedString, PackedString>(EntityId);

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<IPackable2<String>>("StringContent", Field001_Size);
    private static readonly FieldDefn<IPackable2<String>> Field001_Def = (FieldDefn<IPackable2<String>>)Field001_Map.GetLastField();

    public IPackable2<String> StringContent
    {
        get
        {
            return new Packable2String(_memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength));
        }

        set
        {
            ThrowIfFrozen();
            if (!value.IsPacked) ThrowIsNotPackedException();
            value.Memory.CopyTo(_memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength));
        }
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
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
    public const int EntityId = 12;
    private static readonly string? RegistrationError = RegisterEntity<IPackedOctets, PackedOctets>(EntityId);

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<IPackable2<Octets>>("BinaryContent", Field001_Size);
    private static readonly FieldDefn<IPackable2<Octets>> Field001_Def = (FieldDefn<IPackable2<Octets>>)Field001_Map.GetLastField();

    public IPackable2<Octets> BinaryContent
    {
        get
        {
            return new Packable2Octets(_memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength));
        }

        set
        {
            ThrowIfFrozen();
            if (!value.IsPacked) ThrowIsNotPackedException();
            value.Memory.CopyTo(_memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength));
        }
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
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

public sealed partial class Simple : EntityBase, ISimple, IEquatable<Simple>, IBinarySerializable<Simple>
{
    public const int EntityId = 14;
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

public sealed partial class PackedEntity : EntityBase, IPackedEntity, IEquatable<PackedEntity>, IBinarySerializable<PackedEntity>
{
    public const int EntityId = 13;
    private static readonly string? RegistrationError = RegisterEntity<IPackedEntity, PackedEntity>(EntityId);

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<IPackable2<ISimple>>("Entity", Field001_Size);
    private static readonly FieldDefn<IPackable2<ISimple>> Field001_Def = (FieldDefn<IPackable2<ISimple>>)Field001_Map.GetLastField();

    public IPackable2<ISimple> Entity
    {
        get
        {
            return new Packable2Entity<ISimple, Simple>(_memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength));
        }
        set
        {
            ThrowIfFrozen();
            if (!value.IsPacked) ThrowIsNotPackedException();
            value.Memory.CopyTo(_memory.Slice(Field001_Def.ValueOffset, Field001_Def.ValueLength));
        }
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new PackedEntity(this);

    public PackedEntity() : base(PackedEntity.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedEntity), FirstMapError);
    }
    public PackedEntity(ReadOnlySpan<byte> buffer) : base(PackedEntity.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedEntity), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public PackedEntity(PackedEntity source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedEntity), FirstMapError);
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

    public static PackedEntity DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new PackedEntity(buffer);
    }

    public bool Equals(PackedEntity? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedEntity other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackedEntity));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

